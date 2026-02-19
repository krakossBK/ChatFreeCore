using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Entities.Payments;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class TariffPlanQueryExtension
{
    /// <summary>
    /// Добавление тарифного плана.
    /// </summary>
    /// <param name="entity">Сущность тарифного плана.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>Целочисленный идентификатор новой записи.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<int> Add(this IAppDbContext context, TariffPlan entity, CancellationToken cancellationToken) => await Task.FromResult(context.Store(entity).Id);

    /// <summary>
    /// Получение списка существующих активных тарифных планов.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static async Task<TariffPlan[]> GetTariffPlans(this IAppDbContext context, bool? isActive, CancellationToken cancellationToken) => await context.Query<TariffPlan>()
        .Where(c => isActive == null || c.IsActive == isActive)
        .OrderBy(e => new { e.SortOrder, e.Name })
        .ToArrayAsync(cancellationToken);

    public static async Task<TariffPlan> GetTariffPlan(this IAppDbContext context, int tariffPlanId, CancellationToken cancellationToken) => await context.Query<TariffPlan>()
        .Where(w => w.Id == tariffPlanId)
        .FirstOrDefaultAsync(cancellationToken);

    /// <summary>
    /// Проверка возможности покупки тарифного плана пользователем.
    /// </summary>
    /// <param name="tariffPlanId">Идентификатор тарифного плана.</param>
    /// <param name="userId">Идентификатор покупателя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>True, если на балансе пользователя достаточно денег для покупки тарифного плана.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<bool> CanBuy(this IAppDbContext context, int tariffPlanId, int userId, CancellationToken cancellationToken)
    {
        var plan = await context.Query<TariffPlan>().FirstOrDefaultAsync(w => w.Id == tariffPlanId, cancellationToken);
        var user = await context.Query<User>().FirstOrDefaultAsync(w => w.Id == userId, cancellationToken);
        return user.Balance >= plan.Cost;
    }

    /// <summary>
    /// Получение стоимости тарифного плана.
    /// </summary>
    /// <param name="tariffPlanId">Идентификатор тарифного плана.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>Стоимость тарифного плана.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<decimal> GetCost(this IAppDbContext context, int tariffPlanId, CancellationToken cancellationToken) => await context.Query<TariffPlan>()
        .Where(e => e.Id == tariffPlanId)
        .Select(e => e.Cost)
        .FirstOrDefaultAsync(cancellationToken);
}