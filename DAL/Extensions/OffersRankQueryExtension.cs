using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;

namespace ChatFreeCore.DAL.Extensions;

public static class OffersRankQueryExtension
{
    /// <summary>
    /// вычисление Ранга для предложения участника
    /// </summary>
    /// <param name="adId">ID объявления </param>
    /// <param name="isBuy">Если объявление Закупка - то в таблице первое предложение самое низкое по цене, <br/>
    /// последнее самое высокое Для Продажи - наоборот
    /// true == Покупки <br/>
    /// false == Продажи</param>
    /// <returns></returns>
    public static List<RankOffer> GetRankOfferAd(this IAppDbContext context, int adId, bool isBuy) => context.Query<Offer>()
        .Where(w => w.AdId == 2186)
        .ToList()
        .GroupBy(b => new { b.SumProductOffer, b.DateOfPosting })
        .SelectMany(g => (isBuy
                ? g.OrderBy(o => o.SumProductOffer)
                : g.OrderByDescending(o => o.SumProductOffer))
            .ThenBy(s => s.DateOfPosting)
        )
        .Select((s, i) => new RankOffer
        {
            R = i + 1,
            Id = s.Id,
            SenderId = s.SenderId,
            SumProductOffer = s.SumProductOffer,
            DateOfPosting = s.DateOfPosting
        })
        .ToList();

    // {
    //     string OrderBy = isBuy ? "ASC" : "DESC";
    //     string query = $"SELECT ROW_NUMBER() OVER(ORDER BY CONVERT(FLOAT,SumProductOffer) {OrderBy}, DateOfPosting ASC) AS R, id, SenderId, SumProductOffer,  DateOfPosting  from dbo.Offers WHERE  AdId={adId}";
    //
    // }
}