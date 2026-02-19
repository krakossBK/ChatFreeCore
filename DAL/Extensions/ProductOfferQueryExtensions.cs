using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class ProductOfferQueryExtensions
{
    public static List<ProductOffer> GetProductOffers(this IAppDbContext context, int offerId) => [.. context.Query<ProductOffer>().Where(w => w.OfferId == offerId)];

    public static List<ProductOffer> GetProductOffers(this IAppDbContext context, List<int> offerIds) => [.. context.Query<ProductOffer>().Where(w => offerIds.Contains(w.OfferId))];

    public static int AddProductOffer(this IAppDbContext context, ProductOffer productOffer) => context.Store(productOffer).Id;

    public static bool AddProductOffers(this IAppDbContext context, List<ProductOffer> productOffers) => productOffers
        .TrueForAll(o => context.Store(o).Id > 0);

    public static int UpdateProductOffer(this IAppDbContext context, ProductOffer productOffer)
    {
        context.UpdateVm(productOffer);

        return productOffer.Id;
    }

    public static bool UpdateProductOffers(this IAppDbContext context,
                                           List<ProductOffer> productOffers) => productOffers
        .TrueForAll(context.UpdateVm);

    public static bool DeleteProductOffer(this IAppDbContext context, int id) => context.Query<ProductOffer>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    public static bool DeleteProductOffers(this IAppDbContext context, int offerId) => context.Query<ProductOffer>()
        .Where(w => w.OfferId == offerId)
        .ExecuteDelete() > 0;

    public static bool DeleteProductOffers(this IAppDbContext context, List<int> productOffersId) => context.Query<ProductOffer>()
        .Where(w => productOffersId.Contains(w.Id))
        .ExecuteDelete() > 0;
}