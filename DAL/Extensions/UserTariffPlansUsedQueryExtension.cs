using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Entities.Payments;
using ChatFreeCore.Models.Enums;
using ChatFreeCore.Models.Payments;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

// todo refactor
[Obsolete]
public static class UserTariffPlansUsedQueryExtension
{
    private const string UserTariffPlansUsed = "dbo.UserTariffPlansUsed";
    private const string TariffPlans = "dbo.TariffPlans";
    private const string UserTariffPlans = "dbo.UserTariffPlans";
    private const string Ads = "dbo.Ads";

    /// <summary>
    /// Добавление записи об использовании тарифа пользователем.
    /// </summary>
    /// <param name="entity">Сущность с данными об использовании (тарифный план пользователя, объявлении, предложении).</param>
    /// <param name="ct">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task<int?> AddUserTariffPlanUsed(this IAppDbContext context, UserTariffPlanUsed entity, CancellationToken ct)
    {
        var transaction = await context.Database.BeginTransactionAsync(ct);
        try
        {
            var tariff = await context.Query<TariffPlan>()
                .Where(w => w.Id == entity.Id)
                .Select(s => new { s.Unit, s.UserTariffPlan.UserId })
                .FirstOrDefaultAsync(ct);

            var tariffUsed = await context.Query<UserTariffPlanUsed>()
                .Where(w => w.AdId == entity.AdId && w.UserTariffPlan.UserId == tariff.UserId)
                .FirstOrDefaultAsync(ct);
            
            var tariffUsedId = tariffUsed?.Id;

            if (tariff.Unit == TariffUnit.Action && tariffUsedId == null)
                await context.Query<UserTariffPlan>()
                    .Where(w => w.Id == entity.Id && w.CurrentValue > 0)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.CurrentValue, c => c.CurrentValue - 1)
                        .SetProperty(p => p.ClosedAt, c => c.CurrentValue == 1 ? DateTime.UtcNow : (DateTime?)null), ct);

            if (tariffUsedId == null)
                tariffUsedId = context.Store(new UserTariffPlanUsed { AdId = entity.AdId, CreatedAt = entity.CreatedAt, OfferId = entity.OfferId, UserTariffPlanId = entity.UserTariffPlanId }).Id;
            else
                await context.Query<UserTariffPlanUsed>()
                    .Where(w => w.Id == tariffUsedId)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.OfferId, entity.OfferId)
                        .SetProperty(p => p.CreatedAt, entity.CreatedAt), ct);
            await transaction.CommitAsync(ct);

            return tariffUsedId;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(ct);
            return null;
        }
    }

    /// <summary>
    /// Подсчет числа записей использования тарифов пользователем за период для постраничного вывода.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="from">Начало периода.</param>
    /// <param name="to">Завершение периода.</param>
    /// <param name="ct">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static Task<int> GetTariffUsedCount(this IAppDbContext context, int userId, DateTime? from, DateTime? to, CancellationToken ct) => context.Query<UserTariffPlanUsed>()
        .Include(e => e.UserTariffPlan)
        .Where(e => e.UserTariffPlan.UserId == userId)
        .Where(e => from == null || e.CreatedAt >= from)
        .Where(e => to == null || e.CreatedAt < to.Value.AddDays(1))
        .CountAsync(ct);

    /// <summary>
    /// Постраничное получение записей об использовании тарифов пользователем за период.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="page">Номер текущей страницы, начиная с 1.</param>
    /// <param name="pageSize">Число записей на странице.</param>
    /// <param name="from">Начало периода.</param>
    /// <param name="to">Завершение периода.</param>
    /// <param name="ct">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static Task<UserTariffUsedListItemDto[]> GetUserTariffUsedList(this IAppDbContext context, int userId, int page, int pageSize, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var sql = $@"
select utpu.*, tp.{nameof(TariffPlan.Name)} as TariffName, case a.{nameof(Ad.IsBuy)} when 0 then 'Продажа' else 'Закупка' end as AdName, a.{nameof(Ad.DateOfPosting)} as AdDate
    from {UserTariffPlansUsed} utpu
        inner join {UserTariffPlans} utp on utp.{nameof(UserTariffPlan.Id)} = utpu.{nameof(UserTariffPlanUsed.UserTariffPlanId)}
        inner join {TariffPlans} tp on tp.{nameof(TariffPlan.Id)} = utp.{nameof(UserTariffPlan.TariffPlanId)}
        inner join {Ads} a on a.{nameof(Ad.Id)} = utpu.{nameof(UserTariffPlanUsed.AdId)}
    where utp.{nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)}";
        if (from != null) sql += $" and utpu.{nameof(UserTariffPlanUsed.CreatedAt)} >= '{from.Value:yyyy-MM-dd HH:mm:ss}'";
        if (to != null) sql += $" and utpu.{nameof(UserTariffPlanUsed.CreatedAt)} < '{to.Value.AddDays(1):yyyy-MM-dd HH:mm:ss}'";
        sql += $" order by utpu.{nameof(UserTariffPlanUsed.CreatedAt)} desc offset @offset rows fetch next @count rows only";

        var offset = (page - 1) * pageSize;

        return context.Database
            .SqlQueryRaw<UserTariffUsedListItemDto>(sql,
                new SqlParameter(nameof(UserPaymentFile.UserId), userId),
                new SqlParameter("offset", offset),
                new SqlParameter("count", pageSize)
            )
            .ToArrayAsync(ct);
    }

    public static async Task<bool> IsUsed(this IAppDbContext context, int userId, int adId, CancellationToken ct)
    {
        var sql = $@"
select top(1) 1
    from {UserTariffPlansUsed} utpu
        inner join {UserTariffPlans} utp on utp.{nameof(UserTariffPlan.Id)} = utpu.{nameof(UserTariffPlanUsed.UserTariffPlanId)}
        inner join {TariffPlans} tp on tp.{nameof(TariffPlan.Id)} = utp.{nameof(UserTariffPlan.TariffPlanId)}
    where utp.{nameof(UserTariffPlan.UserId)} = @{nameof(UserTariffPlan.UserId)}
        and tp.{nameof(TariffPlan.Unit)} = {(byte)TariffUnit.Action}
        and utpu.{nameof(UserTariffPlanUsed.AdId)} = @{nameof(UserTariffPlanUsed.AdId)}";

        //return await context.Database
        //    .SqlQueryRaw<int>(sql,
        //        new SqlParameter(nameof(UserTariffPlan.UserId), userId),
        //        new SqlParameter(nameof(UserTariffPlanUsed.AdId), adId)
        //    )
        //    .FirstOrDefaultAsync(ct) == 1;
        var ddd = await context.Database
           .SqlQueryRaw<int>(sql,
               new SqlParameter(nameof(UserTariffPlan.UserId), userId),
               new SqlParameter(nameof(UserTariffPlanUsed.AdId), adId)
           ).FirstOrDefaultAsync(ct);



        return ddd == 1;
    }
}