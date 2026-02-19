using Mapster;
using ChatFreeCore.Models.Payments;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserPaymentQueryExtensions
{
    public static async Task<int> Add(this IAppDbContext context, UserAccrualDto data, CancellationToken ct)
    {
        var transaction = await context.Database.BeginTransactionAsync(ct);
        var paymentId = context.Store(new UserPayment { Amount = data.Amount, CreatedAt = data.CreatedAt, UserId = data.UserId, INN = data.INN }).Id;
        context.Store(new TariffAccrual { Id = paymentId, CalculationValue = data.CalculationValue, Cost = data.Cost, TariffPlanId = data.TariffPlanId });
        await transaction.CommitAsync(ct);

        return paymentId;
    }

    public static async Task<int> Add(this IAppDbContext context, UserPaymentDto data, CancellationToken ct)
    {
        var transaction = await context.Database.BeginTransactionAsync(ct);
        var paymentId = context.Store(new UserPayment { Amount = data.Amount, CreatedAt = data.CreatedAt, UserId = data.UserId, INN = data.INN }).Id;
        context.Store(new TariffPayment { Id = paymentId, ErrorReason = data.ErrorReason, IsSuccess = data.IsSuccess, PaymentType = data.PaymentType });
        await transaction.CommitAsync(ct);

        return paymentId;
    }

    public static async Task<UserPaymentListItemDto[]> GetList(this IAppDbContext context, int userId, int page, int pageSize, DateTime? from, DateTime? to, CancellationToken ct) =>
        await (
                from up in context.Query<UserPayment>()
                from ta in context.Query<TariffAccrual>().Include(ta => ta.TariffPlan).Where(ta => ta.Id == up.Id).DefaultIfEmpty()
                from tp in context.Query<TariffPayment>().Where(tp => tp.Id == up.Id).DefaultIfEmpty()
                from upf in context.Query<UserPaymentFile>().Where(upf => upf.UserPaymentId == up.Id).DefaultIfEmpty()
                where
                    up.UserId == userId &&
                    (@from == null || up.CreatedAt >= @from) &&
                    (to == null || up.CreatedAt < to.Value.AddDays(1))
                orderby up.CreatedAt descending
                select new UserPayment
                {
                    Id = up.Id,
                    CreatedAt = up.CreatedAt,
                    Amount = up.Amount,
                    Accrual = ta,
                    Payment = tp,
                    PaymentFile = upf
                }
            )
            .ProjectToType<UserPaymentListItemDto>()
            .Take(pageSize)
            .Skip((page - 1) * pageSize)
            .ToArrayAsync(ct);

    public static async Task<int> GetPaymentsCount(this IAppDbContext context, int userId, DateTime? from, DateTime? to, CancellationToken cancellationToken) => await context.Query<UserPayment>()
        .Where(w => w.UserId == userId)
        .Where(w => from == null || w.CreatedAt >= from)
        .Where(w => to == null || w.CreatedAt < to.Value.AddDays(1))
        .CountAsync(cancellationToken);

    public static async Task RejoinToUser(this IAppDbContext context, int userId, string inn, CancellationToken ct) => await context.Query<UserPayment>()
        .Where(w => w.INN == inn)
        .ExecuteUpdateAsync(e => e.SetProperty(p => p.UserId, userId), ct);

    public static async Task<UserPayment> Get(this IAppDbContext context, int id, CancellationToken ct) => await context.Query<UserPayment>()
        .FirstOrDefaultAsync(w => w.Id == id, ct);

    public static async Task<bool> IsExpence(this IAppDbContext context, int id, CancellationToken cancellationToken) => await context.Query<UserPayment>()
        .Include(e => e.Accrual)
        .AnyAsync(w => w.Id == id && w.Accrual != null, cancellationToken);

    public static async Task SetAmount(this IAppDbContext context, int id, int amount, CancellationToken ct)
    {
        var transaction = await context.Database.BeginTransactionAsync(ct);
        await context.Query<UserPayment>().Where(w => w.Id == id).ExecuteUpdateAsync(e => e.SetProperty(p => p.Amount, amount), ct);
        await context.Query<TariffPayment>().Where(w => w.Id == id).ExecuteUpdateAsync(e => e.SetProperty(p => p.ErrorReason, "Сумма изменена администратором"), ct);
        await transaction.CommitAsync(ct);
    }
}