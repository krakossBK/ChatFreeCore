using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Entities.Payments;
using ChatFreeCore.Models.Enums;
using ChatFreeCore.Models.Payments;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserTariffPlanQueryExtensions
{
    private const string UserTariffPlans = "dbo.UserTariffPlans";
    private const string TariffPlans = "dbo.TariffPlans";

    /// <summary>
    /// Добавление подписки пользователя на тарифный план.
    /// </summary>
    /// <param name="entity">Сущность подписки пользователя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>Целочисленный идентификтор новой записи.</returns>
    /// <exception cref="Exception"></exception>
    public static Task<int> Add(this IAppDbContext context, UserTariffPlan entity, CancellationToken cancellationToken) => Task.FromResult(context.Store(entity).Id);

    /// <summary>
    /// Получение списка подписок пользователей на тарифный план.
    /// </summary>
    /// <param name="isActive">Признак активных подписок.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>Массив сущностей подписок.</returns>
    /// <exception cref="Exception"></exception>
    public static Task<UserTariffPlan[]> Get(this IAppDbContext context, bool? isActive, CancellationToken cancellationToken) => context.Query<UserTariffPlan>()
        .Where(w => isActive == null ? w.ClosedAt == null : w.ClosedAt != null)
        .OrderByDescending(w => w.ActivatedAt)
        .ToArrayAsync(cancellationToken);

    /// <summary>
    /// Признак наличия у пользователя оплаченного активного тарифного плана.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task<bool> IsPayed(this IAppDbContext context, int userId, CancellationToken cancellationToken)
    {
        var sql = $@"
declare @tariffPlanId int, @unit tinyint;
select top(1) @tariffPlanId = utp.{nameof(UserTariffPlan.TariffPlanId)}
    from {UserTariffPlans} utp
        inner join {TariffPlans} tp on tp.{nameof(TariffPlan.Id)} = utp.{nameof(UserTariffPlan.TariffPlanId)}
    where (utp.{nameof(UserTariffPlan.ClosedAt)} is null or (tp.{nameof(TariffPlan.Unit)} = {(byte)TariffUnit.Day} and utp.{nameof(UserTariffPlan.ClosedAt)} > getutcdate()))
        and utp.{nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)};
if @tariffPlanId is null
begin
    select 0;
end
else
begin
    select top(1) @unit = {nameof(TariffPlan.Unit)} from {TariffPlans} where {nameof(TariffPlan.Id)} = @tariffPlanId;
    if @unit = {(byte)TariffUnit.Day}
    begin
        update {UserTariffPlans}
            set {nameof(UserTariffPlan.ClosedAt)} = dateadd(day, {nameof(UserTariffPlan.Value)}, {nameof(UserTariffPlan.ActivatedAt)})
            where {nameof(UserTariffPlan.ClosedAt)} is null
                and {nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)}
                and dateadd(day, {nameof(UserTariffPlan.Value)}, {nameof(UserTariffPlan.ActivatedAt)}) >= getutcdate();
    end
    else
    begin
        update {UserTariffPlans}
            set {nameof(UserTariffPlan.ClosedAt)} = getutcdate()
            where {nameof(UserTariffPlan.ClosedAt)} is null
                and {nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)}
                and {nameof(UserTariffPlan.CurrentValue)} = 0;
    end;
    select 1
        from {UserTariffPlans} utp
            inner join {TariffPlans} tp on tp.{nameof(TariffPlan.Id)} = utp.{nameof(UserTariffPlan.TariffPlanId)}
        where (utp.{nameof(UserTariffPlan.ClosedAt)} is null or (tp.{nameof(TariffPlan.Unit)} = {(byte)TariffUnit.Day} and utp.{nameof(UserTariffPlan.ClosedAt)} > getutcdate()))
            and utp.{nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)};
end;";
        return await context.Database
            .ExecuteSqlRawAsync(sql,
                new SqlParameter("UserId", userId)
            ) == 1;
    }

    /// <summary>
    /// Покупка тарифного плана.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="tariffPlanId">Идентфикатор тарифного плана.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="ct">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task Buy(this IAppDbContext context, int tariffPlanId, int userId, CancellationToken ct)
    {
        var tr = await context.Database.BeginTransactionAsync(ct);
        try
        {
            var tariffPlan = await context.Query<TariffPlan>().FirstAsync(w => w.Id == tariffPlanId, ct);
            var user = await context.Query<User>().FirstAsync(w => w.Id == userId, ct);

            user.IsTrial = false;
            user.Balance -= tariffPlan.Cost;

            context.UpdateVm(user);
            await context.Query<UserTariffPlan>()
                .Where(w => w.UserId == userId && w.ClosedAt == null)
                .ExecuteUpdateAsync(e => e
                    .SetProperty(p => p.ClosedAt, DateTime.UtcNow), ct);
            context.Store(new UserTariffPlan { UserId = userId, TariffPlanId = tariffPlanId, Value = tariffPlan.Value ?? 0, CurrentValue = tariffPlan.Value ?? 0 });
            await tr.CommitAsync(ct);
        }
        catch (Exception)
        {
            await tr.RollbackAsync(ct);
        }
    }

    /// <summary>
    /// Получение информации о текущем тарифном плане пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task<CurrentPlanDto?> GetCurrentPlan(this IAppDbContext context, int userId, CancellationToken ct)
    {
        var userPlan = await context.Query<UserTariffPlan>()
            .Include(e => e.TariffPlan)
            .Where(w => w.UserId == userId && (w.ClosedAt == null || w.ClosedAt > DateTime.UtcNow))
            .Select(s => new CurrentPlanDto
            {
                Id = s.Id,
                Name = s.TariffPlan.Name,
                Unit = s.TariffPlan.Unit,
                EndsAt = s.TariffPlan.Unit == TariffUnit.Day ? s.ActivatedAt.AddDays(s.Value) : DateTime.UtcNow.AddYears(1),
                CurrentValue = s.CurrentValue
            })
            .FirstOrDefaultAsync(ct);

        if (userPlan is { Unit: TariffUnit.Day } && userPlan.EndsAt <= DateTime.UtcNow || userPlan is { Unit: TariffUnit.Action, CurrentValue: <= 0 })
        {
            await context.Query<UserTariffPlan>().Where(w => w.Id == userPlan.Id)
                .ExecuteUpdateAsync(e => e
                    .SetProperty(p => p.ClosedAt, userPlan.EndsAt), ct);
            return null;
        }

        return userPlan;
    }

    /// <summary>
    /// Отмена тарифного плана (тестовый запрос).
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="ct">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task ResetTariff(this IAppDbContext context, int userId, CancellationToken ct) => await context.Query<UserTariffPlan>()
        .Where(w => w.UserId == userId && w.ClosedAt == null)
        .ExecuteDeleteAsync(ct);
}