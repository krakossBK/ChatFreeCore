using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AuctionsExtensions
{
    public static int AddAuction(this IAppDbContext context, Auction auction) => context.Store(auction).Id;

    public static Auction? GetAuction(this IAppDbContext context, int id) => context.Query<Auction>()
        .FirstOrDefault(f => f.Id == id);

    public static List<Auction> GetAuctions(this IAppDbContext context, int adId, int? userId = null)
    {
        var query = context.Query<Auction>()
            .Where(f => f.AdId == adId);
        if (userId.HasValue)
            throw new NotImplementedException();
        //     query = query.Where(w => w.UserId == userId);

        return query.ToList();
    }

    public static bool DeleteAuction(this IAppDbContext context, int id) => context.Query<Auction>()
        .Where(f => f.Id == id)
        .ExecuteDelete() > 0;
}