using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdViewsExtensions
{
    public static int AddAdView(this IAppDbContext context, AdView adView) => context.Store(adView).Id;

    public static List<AdView> GetAdViews(this IAppDbContext context, int? userId = null, int? adId = null, DateTime? createdFrom = null)
    {
        var query = context.Query<AdView>();

        if (userId.HasValue)
            query = query.Where(w => w.UserId == userId);

        if (adId.HasValue)
            query = query.Where(w => w.AdId == adId);

        if (createdFrom.HasValue)
            query = query.Where(w => w.Created == createdFrom);

        return query.ToList();
    }

    public static bool DeleteAdView(this IAppDbContext context, int id) => context.Query<AdView>().Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}