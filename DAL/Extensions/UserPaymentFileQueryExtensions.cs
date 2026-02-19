using ChatFreeCore.Models.Payments;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserPaymentFileQueryExtensions
{
    public static async Task<int> Add(this IAppDbContext context, UserPaymentFile entity, CancellationToken cancellationToken) =>
        await Task.FromResult(context.Store(entity).Id);

    public static async Task<UserPaymentFileListItemDto[]> GetPaymentFileList(this IAppDbContext context, int userId, int page, int pageSize, DateTime? from, DateTime? to, CancellationToken cancellationToken) => await context.Query<UserPaymentFile>()
        .Where(w => w.UserId == userId)
        .Where(w => from == null || w.CreatedAt >= from)
        .Where(w => to == null || w.CreatedAt < to.Value.AddDays(1))
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(s => new UserPaymentFileListItemDto
        {
            Id = s.Id,
            FileName = s.FileName,
            CreatedAt = s.CreatedAt,
            //IsLinked =
            //Url = s.Url,
            IsLinked = s.UserPaymentId != null,
            Url = $"/dcontent/payment-files/{s.FileName}"
        })
        .OrderByDescending(e => e.CreatedAt)
        .ToArrayAsync(cancellationToken);

    public static async Task<int> GetPaymentFileCount(this IAppDbContext context, int userId, DateTime? from, DateTime? to, CancellationToken cancellationToken) => await context.Query<UserPaymentFile>()
        .Where(w => w.UserId == userId)
        .Where(w => from == null || w.CreatedAt >= from)
        .Where(w => to == null || w.CreatedAt < to.Value.AddDays(1))
        .CountAsync(cancellationToken);

    public static async Task<UserPaymentFileSelectItemDto[]> GetUnlinkeds(this IAppDbContext context, int userId, CancellationToken cancellationToken) => await context.Query<UserPaymentFile>()
        .Where(w => w.UserId == userId && w.UserPaymentId == null)
        .OrderByDescending(e => e.CreatedAt)
        .Select(s => new UserPaymentFileSelectItemDto
        {
            Id = s.Id,
            CreatedAt = s.CreatedAt,
            Url = $"/dcontent/payment-files/{s.FileName}"
        })
        .ToArrayAsync(cancellationToken);

    public static async Task LinkToPayment(this IAppDbContext context, int fileId, int paymentId, CancellationToken cancellationToken) => await context.Query<UserPaymentFile>()
        .Where(w => w.Id == fileId)
        .ExecuteUpdateAsync(e => e
                .SetProperty(p => p.UserPaymentId, paymentId),
            cancellationToken);
}