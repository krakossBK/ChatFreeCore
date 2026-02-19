using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class OfferViewQueryExtension
{
    public static int AddOfferView(this IAppDbContext context, OfferView offerView) => context.Store(offerView).Id;

    public static List<OfferView> GetOfferViews(this IAppDbContext context, int? userId = null, List<int>? offerIds = null, DateTime? createdFrom = null) => context.Query<OfferView>()
        .Where(w => userId == null || w.UserId == userId)
        .Where(w => offerIds == null || offerIds.Contains(w.OfferId))
        .Where(w => createdFrom == null || w.Created > createdFrom)
        .ToList();

    public static bool DeleteOfferViews(this IAppDbContext context, int offerId) => context.Query<OfferView>()
        .Where(w => w.OfferId == offerId)
        .ExecuteDelete() > 0;
}