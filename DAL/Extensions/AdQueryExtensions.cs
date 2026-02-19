using DocumentFormat.OpenXml.Office2010.Excel;
using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdQueryExtensions
{
    /// <summary>
    /// получения всех данных по Объявлению
    /// </summary>
    public static Ad? GetAd(this IAppDbContext context, int id) => context.Query<Ad>()
        .Include(e => e.Products)
        .FirstOrDefault(f => f.Id == id);

    /// <summary>
    /// получения всех данных по Объявлению
    ///  AdsViewModel 
    /// </summary>
    public static AdsViewModel GetAdViewModel(this IAppDbContext context, int id) => context.Query<Ad>()
                                        .Include(e => e.Products)
                                        .Include(e => e.City)
                                        .Where(w => w.Id == id)
                                        .ProjectToType<AdsViewModel>()
                                        .SingleOrDefault();

    /// <summary>
    /// получения всех данных по Объявлению
    /// </summary>
    public static AdsViewModel? GetAdVModel(this IAppDbContext context, int id) => context.Query<Ad>()
        .AsEnumerable()
        .Select(s => s.Adapt<AdsViewModel>())
        .FirstOrDefault(f => f.Id == id);

    public static List<Ad> GetAds(this IAppDbContext context,
                                  int? adStatusId = null,
                                  int? adStatusIdNotPublished = null,
                                  int? senderId = null,
                                  List<int>? adStatusIds = null,
                                  bool? isSendedExpiredMessage = null,
                                  List<int>? ids = null,
                                  bool? isUnpublishedByUser = null,
                                  bool? isBuy = null,
                                  int? moderateResultId = null,
                                  List<int>? moderateResultIds = null)
        => [.. context.GetAdsQuery(
        adStatusId,
        adStatusIdNotPublished,
        senderId,
        adStatusIds,
        isSendedExpiredMessage,
        ids,
        isUnpublishedByUser,
        isBuy,
        moderateResultId,
        moderateResultIds)];
    
    public static IQueryable<Ad> GetAdsQuery(
        this IAppDbContext context,
        int? adStatusId = null,
        int? adStatusIdNotPublished = null,
        int? senderId = null,
        List<int>? adStatusIds = null,
        bool? isSendedExpiredMessage = null,
        List<int>? ids = null,
        bool? isUnpublishedByUser = null,
        bool? isBuy = null,
        int? moderateResultId = null,
        List<int>? moderateResultIds = null)
    {
        var now = C.MoscowDateTime;
        var query = context.Query<Ad>()
            .Include(e => e.Products)
            .Include(e => e.Sender)
            .Include(e => e.City)
            .Include(e => e.Offers)
            .Where(w => true);

        if (moderateResultIds != null)
        {
            if (moderateResultIds.Count == 0)
                return Array.Empty<Ad>().AsQueryable();

            query = query.Where(w => moderateResultIds.Contains((int)w.ModerateResult));
        }
        else if (moderateResultId != null)
        {
            query = query.Where(w => (int)w.ModerateResult == moderateResultId);
        }

        if (adStatusIds != null)
        {
            if (adStatusIds.Count == 0)
                return Array.Empty<Ad>().AsQueryable();

            query = query.Where(w => adStatusIds.Contains((int)w.AdStatus));
        }
        else if (adStatusId != null)
        {
            query = adStatusId switch
            {
                (int)AdStatuses.Published => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate > now),
                (int)AdStatuses.Expired => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate < now),
                _ => query.Where(w => w.AdStatus == (AdStatuses)adStatusId)
            };
        }
        if (adStatusIdNotPublished != null)
            query = query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate < now);

        if (senderId != null)
            query = query.Where(w => w.SenderId == senderId);

        if (isSendedExpiredMessage.HasValue)
            query = query.Where(w => w.IsSendedExpiredMessage == isSendedExpiredMessage.Value);

        if (ids != null)
        {
            if (ids.Count == 0)
                return Array.Empty<Ad>().AsQueryable();

            query = query.Where(w => ids.Contains(w.Id));
        }

        if (isUnpublishedByUser.HasValue)
            query = query.Where(w => w.IsUnpublishedByUser == isUnpublishedByUser);

        if (isBuy.HasValue)
            query = query.Where(w => w.IsBuy == isBuy);

        return query;
    }


    public static IQueryable<Ad> GetAdsByIds(this IAppDbContext context, List<int>? ids, bool showDeleted = false)
    {
        if (ids == null || ids.Count == 0)
            return Array.Empty<Ad>().AsQueryable();

        var query = context.Query<Ad>()
            .Where(w => ids.Contains(w.Id));

        if (!showDeleted)
            query = query.Where(w => w.AdStatus != AdStatuses.Deleted);

        return query;
    }

    /// <summary>
    /// Метод отбора для блока Похожие объявления по isBuy, cityId, productCategoryId
    /// </summary>
    public static IQueryable<Ad> GetAdsProductCityIdCategoryId(this IAppDbContext context, bool isBuy, int cityId, string productCategoryIdx) =>
        context.Query<Ad>()
            .Include(e => e.Products)
        .Include(e => e.City)
            // string query = $@"select ap.ProductCategoryId, ap.AdId, a.*
            // 			from dbo.AdProducts as ap
            // 			join dbo.Ads as a on ap.AdId=a.Id
            //                         and ap.ProductCategoryId =" + productCategoryId + " " +
            //                "and a.CityId=" + cityId + " " +
            //                "and a.IsBuy=" + (isBuy ? "1" : "0") + " " +
            //                "and a.AdStatusId=" + (int)AdStatuses.Published + " " +
            //                "and a.ActiveToDate is not null and a.ActiveToDate > @Now " +
            //                "and a.ModerateResultId = " + (int)ModerateResults.Accepted;
            .Where(w => w.Products.Any(a => a.OkdpCategoryIdx == productCategoryIdx))
            .Where(w =>
                w.CityId == cityId &&
                w.IsBuy == isBuy &&
                w.AdStatus == AdStatuses.Published &&
                w.ActiveToDate > C.MoscowDateTime &&
                w.ModerateResult == ModerateResults.Accepted
            );

    /// <summary>
    /// Метод отбора для блока Похожие объявления по isBuy, productCategoryId
    /// </summary>
    public static IQueryable<Ad> GetAdsProductCategoryId(this IAppDbContext context, bool isBuy, string okdpIdx) =>
        context.Query<Ad>()
        .Include(e => e.Products)
        .Include(e => e.City)
            // string query = $@"select ap.ProductCategoryId, ap.AdId, a.*
            // 			from dbo.AdProducts as ap
            // 			join dbo.Ads as a on ap.AdId=a.Id
            //                         and ap.ProductCategoryId =" + productCategoryId + " " +
            //                "and a.IsBuy=" + (isBuy ? "1" : "0") + " " +
            //                "and a.AdStatusId=" + (int)AdStatuses.Published + " " +
            //                "and a.ActiveToDate is not null and a.ActiveToDate > @Now " +
            //                "and a.ModerateResultId = " + (int)ModerateResults.Accepted;
            .Where(w => w.Products.Any(a => a.OkdpCategoryIdx == okdpIdx))
            .Where(w =>
                w.IsBuy == isBuy &&
                w.AdStatus == AdStatuses.Published &&
                w.ActiveToDate > C.MoscowDateTime &&
                w.ModerateResult == ModerateResults.Accepted
            );

    public static List<AdsViewModel> GetFavoriteAds(this IAppDbContext context, int userId, bool? isBuy = null, List<int>? adIds = null)
    {
        var query = context.Query<Ad>()
            .Include(e => e.UserFavoriteAd)
            .Include(e => e.City)
            .Where(w =>
                w.UserFavoriteAd.Any(a => a.UserId == userId))
            .OrderByDescending(o => o.UserFavoriteAd.First(f => f.UserId == userId).Created)
            .AsQueryable();

        if (isBuy.HasValue) 
            query = query.Where(w => w.IsBuy == isBuy);

        if (adIds != null) 
            query = query.Where(w => adIds.Contains(w.Id));

        using var scope = new MapContextScope();

        scope.Context.Parameters.TryAdd("currentUserId", userId);

        var projected = query.ProjectToType<AdsViewModel>();

        return [.. projected];
    }

    // Сохрание даты проверки объявления на нецензурные слова 
    public static int UpdateAdSendedToHumanModeration(this IAppDbContext context, int id, DateTime sendedToHumanModeration) => context.Query<Ad>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(calls => calls
            .SetProperty(f => f.SendedToHumanModeration, sendedToHumanModeration));
    /// <summary>
    /// Отображение данные по Объявлениям
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="adStatusId">Статус (int)AdStatuses.Published</param>
    /// <param name="adStatusesId">List Статусы Объявлений</param>
    /// <param name="okdpsIdx">List Idx ОКПД</param>
    /// <param name="citiesId">List ИД городов</param>
    /// <param name="usersId">List ИД юзеров</param>
    /// <param name="isBuy">isBuy</param>
    /// <param name="searchWord">слово целиком или основа слова для поиска</param>
    /// <param name="fullWord">признак того как настроить поиск - слово целиком или основа слова</param>
    /// <param name="moderateResultId">Статус (int)ModerateResults.Accepted</param>
    /// <returns></returns>
    public static IQueryable<Ad> GetAdsForSearchPage(
        this IAppDbContext context,
        int? adStatusId,
        List<int>? adStatusesId = null,
        List<string>? okdpsIdx = null,
        List<int>? citiesId = null,
        List<int>? usersId = null,
        bool? isBuy = null,
        string? searchWord = null,
        bool? fullWord = null,
        int? moderateResultId = null)
    {
        var now = C.MoscowDateTime;
        var query = context.Query<Ad>();

        if (fullWord != null)
        {
            if ((bool)fullWord)
                query = query.Where(w =>
                EF.Functions.Like(w.FullName, searchWord)
                || w.Products.Any(ap =>
                EF.Functions.Like(ap.ProductDescription, searchWord)));

            else
                query = query.Where(w =>
                w.Products.Any(ap =>
                ap.ProductDescriptionRoot.Contains(searchWord)));
        }
        if (okdpsIdx != null
            && okdpsIdx.Count != 0)
            query = query.Where(w => w.Products.Any(w => okdpsIdx.Any(cIdx => w.OkdpCategoryIdx.StartsWith(cIdx))));

        if (usersId != null
            && usersId.Count > 0)
            query = query.Where(w => usersId.Contains(w.SenderId));

        if (citiesId != null
            && citiesId.Count > 0)
            query = query.Where(w => citiesId.Contains(w.CityId.Value));

        if (isBuy != null)
            query = query.Where(w => w.IsBuy == isBuy);

        if (adStatusesId != null
            && adStatusesId.Count > 0)
            query = query.Where(w => adStatusesId.Contains((int)w.AdStatus));
        else
        {
            if (adStatusId == (int)AdStatuses.Published)
                query = query.Where(w =>
                    w.AdStatus == AdStatuses.Published &&
                    w.ActiveToDate > now);
            else if (adStatusId == (int)AdStatuses.Expired)
                query = query.Where(w =>
                    w.AdStatus == AdStatuses.Published &&
                    w.ActiveToDate < now);
            else
                query = query.Where(w => w.AdStatus == (AdStatuses)adStatusId);
        }

        if (moderateResultId.HasValue)
            query = query.Where(w => (int)w.ModerateResult == moderateResultId);

        query = query.Include(e => e.Sender);
        query = query.Include(e => e.City);
        query = query.Include(e => e.Products);

        return query;
    }
    /*
     
      if (!string.IsNullOrWhiteSpace(productName))
            {
                productName = productName.TrimAndReduce();
                query = query.Where(w =>
                    w.Products.Any(ap => EF.Functions.Like(ap.ProductDescription, productName)) 
                                        || EF.Functions.Like(w.Description, productName));


    Cannot use a CONTAINS or FREETEXT predicate on table or indexed view 'AdProducts' because it is not full-text indexed

                query = query.Where(w => EF.Functions.FreeText(w.FullName,productName)
                                        || w.Products.Any(ap => EF.Functions.FreeText(ap.ProductDescription, productName)));

            }
     */
    public static int AddAd(this IAppDbContext context, Ad ad) => context.Store(ad).Id;
}