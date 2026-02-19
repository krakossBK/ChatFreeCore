using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class BidsExtensions
{
    public static int AddBid(this IAppDbContext context, Bid bid) => context.Store(bid).Id;

    public static Bid GetBid(this IAppDbContext context, int id) => context.Query<Bid>().FirstOrDefault(b => b.Id == id);

    public static List<Bid> GetBids(this IAppDbContext context, int adId, int? userId = null)
    {
        var query = context.Query<Bid>().Where(b => b.AdId == adId);

        if (userId.HasValue)
            query = query.Where(w => w.UserId == userId);

        return query.ToList();
    }

    public static bool DeleteBid(this IAppDbContext context, int id) => context.Query<Bid>()
        .Where(b => b.Id == id)
        .ExecuteDelete() > 0;
}