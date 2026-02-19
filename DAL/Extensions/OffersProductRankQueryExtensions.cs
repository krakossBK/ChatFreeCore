using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class OffersProductRankQueryExtensions
{
    /// <summary>
    /// вычисление Ранга для предложения участника
    /// вычисление Ранга по предложениям участников по каждому продукту отдельно
    /// </summary>
    /// <param name="adId">ID объявления </param>
    /// <param name="isBuy">Если объявление Закупка - то в таблице первое предложение самое низкое по цене, <br/>
    /// последнее самое высокое Для Продажи - наоборот
    /// true == Покупки <br/>
    /// false == Продажи</param>
    /// <param name="productCategoryId">ID выбранного товара</param>
    /// <returns></returns>
    public static List<RankProductOffer> GetRankProductOffers(this IAppDbContext context, int adId, bool isBuy, string okdpCategoryIdx)
    {
        // var orderBy = isBuy ? "ASC" : "DESC";
        // var sql = "SELECT ROW_NUMBER() OVER(ORDER BY CONVERT(FLOAT,ProductOffers.PricePerWeight * AdProducts.Weight) @orderBy, Offers.DateOfPosting  ASC) AS R, " +
        //           "Users.Id AS SenderId,  " +
        //           "AdProducts.ProductCategoryId AS ProductCatId,  " +
        //           "Offers.Id AS OfferId, ISNULL(Offers.Modified, Offers.DateOfPosting) AS OfferDateOfPosting, " +
        //           "ProductOffers.PricePerWeight AS OfferPricePerWeight, " +
        //           "ProductOffers.PricePerWeight * AdProducts.Weight AS SumEachProduct " +
        //           "FROM Offers " +
        //           "RIGHT OUTER JOIN  Users ON Offers.SenderId = Users.Id " +
        //           "LEFT OUTER JOIN ProductOffers ON Offers.Id = ProductOffers.OfferId " +
        //           "RIGHT OUTER JOIN AdProducts ON ProductOffers.ProductId = AdProducts.Id " +
        //           "WHERE (Offers.AdId = @adId AND AdProducts.ProductCategoryId=@productCategoryId)";
        var query = context.Query<Offer>()
            .Include(e => e.ProductOffers).ThenInclude(e => e.Product)
            .Include(e => e.Sender)
            .Where(w => w.AdId == adId)
            .SelectMany(o => o.ProductOffers
                .Where(po => po.Product.OkdpCategoryIdx == okdpCategoryIdx)
                .Select(po => new
                {
                    R = po.EachSumPriceProductOffer,
                    o.DateOfPosting,
                    OfferId = o.Id,
                    OfferAdId = o.AdId,
                    o.SenderId,
                    OkdpCatIdx = po.Product.OkdpCategoryIdx,
                    OfferDateOfPosting = o.Modified ?? o.DateOfPosting,
                    OfferPricePerWeight = po.PricePerWeight,
                    EachSumEachProduct = po.EachSumPriceProductOffer,
                    OfferSender = o.Sender
                }))
            .Where(w => w.OfferAdId == adId && w.OkdpCatIdx == okdpCategoryIdx);

        var ordered = isBuy
            ? query.OrderBy(o => o.EachSumEachProduct)
            : query.OrderByDescending(o => o.EachSumEachProduct);

        ordered = ordered
            .ThenByDescending(e => e.DateOfPosting);

        return [.. ordered.ProjectToType<RankProductOffer>()];
    }
}