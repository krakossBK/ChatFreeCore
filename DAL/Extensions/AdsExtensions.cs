using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

/// <summary>
/// Обявления Расширения
/// </summary>
public static class AdsExtensions
{
    public static List<Ad> GetAdsAllForTest(this IAppDbContext context) => [.. context.Query<Ad>()];

    public static int GetAdsCount(this IAppDbContext context, int? adStatusId = (int)AdStatuses.Published, int? senderId = null, List<int>? adStatusIds = null, bool? isSendedExpiredMessage = null)
    {
        var now = C.MoscowDateTime;
        var query = context.Query<Ad>()
            .Where(w => w.AdStatus != AdStatuses.Deleted && w.ModerateResult == ModerateResults.Accepted);

        if (adStatusIds != null && adStatusIds.Count != 0 && adStatusIds.Count > 0)
            query = query.Where(w => adStatusIds.Contains((int)w.AdStatus));
        else if (adStatusId != null)
        {
            if (adStatusId == (int)AdStatuses.Published)
                query = query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate > now);
            else if (adStatusId == (int)AdStatuses.Expired)
                query = query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate < now);
            else
                query = query.Where(w => (int)w.AdStatus == adStatusId);
        }
        if (senderId != null)
            query = query.Where(w => w.SenderId == senderId);

        if (isSendedExpiredMessage.HasValue)
            query = query.Where(w => w.IsSendedExpiredMessage == isSendedExpiredMessage);

        return query.Count();
    }

    /// <summary>
    /// отбор Объявлений - AdStatus == AdStatuses.Moderation
    /// </summary>
    /// <param name="context"></param>
    /// <returns>List<Ad></returns>
    public static List<Ad> GetAdsForModeration(this IAppDbContext context) => [.. context.Query<Ad>().Where(w => w.ModerateResult == ModerateResults.NotChecked && w.AdStatus == AdStatuses.Moderation)];

    public static bool UpdateAd(this IAppDbContext context, Ad ad) => context.Query<Ad>()
        .Where(w => w.Id == ad.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.SenderId, ad.SenderId)
            .SetProperty(p => p.DateOfPosting, ad.DateOfPosting)
            .SetProperty(p => p.ActiveToDate, ad.ActiveToDate)
            .SetProperty(p => p.FullName, ad.FullName)
            .SetProperty(p => p.Description, ad.Description)
            .SetProperty(p => p.CityId, ad.CityId)
            .SetProperty(p => p.DeliveryType, ad.DeliveryType)
            .SetProperty(p => p.DeliveryAddress, ad.DeliveryAddress)
            .SetProperty(p => p.DeliveryLoadType, ad.DeliveryLoadType)
            .SetProperty(p => p.DeliveryWay, ad.DeliveryWay)
            .SetProperty(p => p.TermsOfPayments, ad.TermsOfPayments)
            .SetProperty(p => p.DefermentPeriod, ad.DefermentPeriod)
            .SetProperty(p => p.PartialPrepayment, ad.PartialPrepayment)
            .SetProperty(p => p.Nds, ad.Nds)
            .SetProperty(p => p.PartOffersAllowed, ad.PartOffersAllowed)
            .SetProperty(p => p.OffersVisibleToOtherUsers, ad.OffersVisibleToOtherUsers)
            .SetProperty(p => p.RankOffersVisible, ad.RankOffersVisible)
            .SetProperty(p => p.UsersVisibleBestPriceOffers, ad.UsersVisibleBestPriceOffers)
            .SetProperty(p => p.NotifyRegularClients, ad.NotifyRegularClients)
            .SetProperty(p => p.ViewsCount, ad.ViewsCount)
            .SetProperty(p => p.AdStatus, ad.AdStatus)
            .SetProperty(p => p.IsBuy, ad.IsBuy)
            .SetProperty(p => p.AvailableForAllUsers, ad.AvailableForAllUsers)
            .SetProperty(p => p.ModerateResult, ad.ModerateResult)
            .SetProperty(p => p.IsSendedExpiredMessage, ad.IsSendedExpiredMessage)
            .SetProperty(p => p.WhyNeedHumanModeration, ad.WhyNeedHumanModeration)
            .SetProperty(p => p.SendedToHumanModeration, ad.SendedToHumanModeration)
            .SetProperty(p => p.Deleted, ad.Deleted)
            .SetProperty(p => p.CloseOffers, ad.CloseOffers)
            .SetProperty(p => p.RepeatAd, ad.RepeatAd)
            .SetProperty(p => p.DateSellBuy, ad.DateSellBuy)
            .SetProperty(p => p.DateSummarizing, ad.DateSummarizing)) > 0;

    public static bool ChangeAdStatus(this IAppDbContext context, int adId, int adStatusId, bool sendRequesContract, bool contractConcluded) =>
        context.Query<Ad>()
            .Where(w => w.Id == adId)
            .ExecuteUpdate(e => e
                .SetProperty(p => p.AdStatus, (AdStatuses)adStatusId)
                .SetProperty(p => p.SendRequesContract, src => sendRequesContract ? C.MoscowDateTime : src.SendRequesContract)
                .SetProperty(p => p.ContractConcluded, src => contractConcluded ? C.MoscowDateTime : src.ContractConcluded)
            ) > 0;

    /// <summary>
    /// Записать результат того что контракт заключен 
    /// </summary>
    /// <param name="adId">Id объявления </param>
    /// <param name="adStatusId">статус Объявления </param>
    /// <param name="activeUntilDate">Время заключения контракта</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool ChangeAdStatusToFinishedAndActiveUntilDateToNow(this IAppDbContext context, int adId, int adStatusId, DateTime activeUntilDate) =>
        context.Query<Ad>()
            .Where(w => w.Id == adId)
            .ExecuteUpdate(e => e
                .SetProperty(p => p.AdStatus, (AdStatuses)adStatusId)
                .SetProperty(p => p.ActiveToDate, activeUntilDate)
                .SetProperty(p => p.ContractConcluded, activeUntilDate)
                .SetProperty(p => p.ShowInDealsHistory, true)
            ) > 0;

    public static bool UpdateAdModerateResult(this IAppDbContext context, int adId, int moderateResultId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, (ModerateResults)moderateResultId)
        ) > 0;

    public static bool UpdateAdSetIsSendedExpiredMessage(this IAppDbContext context, int adId, bool isSendedExpiredMessage) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsSendedExpiredMessage, isSendedExpiredMessage)
        ) > 0;

    /// <summary>
    /// Установить признак того что по Объявлениям у которых Истек срок действия <br />
    /// отправлено системное сообщение организатору и письмо на его почту 
    /// </summary>
    /// <param name="adIds">Id объявлений </param>
    /// <param name="isSendedExpiredMessage">TRUE</param>
    /// <returns></returns>
    public static bool UpdateAdSetIsSendedExpiredMessage(this IAppDbContext context, List<int> adIds, bool isSendedExpiredMessage) => context.Query<Ad>()
        .Where(w => adIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsSendedExpiredMessage, isSendedExpiredMessage)
        ) > 0;

    public static void UpdateAdAddOneView(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ViewsCount, s => s.ViewsCount + 1)
        );

    // todo fixme service
    public static bool UpdateAdStatus(this IAppDbContext context, ChatService chatService, int adStatusId, int? adId = null, List<int>? adIds = null, ModerateResults moderateResult = ModerateResults.Accepted)
    {
        if (adId == null && adIds == null)
            throw new Exception("Не передано условие выборки для обновления статуса объявлений");

        var result = context.Query<Ad>()
            .Where(w => adIds != null ? adIds.Contains(w.Id) : w.Id == adId)
            .ExecuteUpdate(e => e
                .SetProperty(p => p.AdStatus, (AdStatuses)adStatusId)
                .SetProperty(p => p.ModerateResult, moderateResult)
                .SetProperty(p => p.Deleted, s => adStatusId == (int)AdStatuses.Deleted ? C.MoscowDateTime : s.Deleted)
            ) > 0;

        if (adId != null)
            chatService.RefreshAdNotification(adId.Value);
        else if (adIds != null)
        {
            foreach (var id in adIds)
            {
                chatService.RefreshAdNotification(id);
            }
        }
        return result;
    }
    public static int GetFavoritesCount(this IAppDbContext context, int adId) => context
        .Query<UserFavoriteAd>()
        .Count(w => w.AdId == adId);

    public static bool UpdateAdDoNotShowInDealsHistory(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ShowInDealsHistory, false)) > 0;


    public static bool UpdateAdsDoNotShowInDealsHistory(this IAppDbContext context, List<int> adIds) => context.Query<Ad>()
        .Where(w => adIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ShowInDealsHistory, false)) > 0;

    public static bool UpdateAdActiveUntilDate(this IAppDbContext context, int id, DateTime date, bool isUnpublishedByUser, int adStatusId) => context.Query<Ad>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ActiveToDate, date)
            .SetProperty(p => p.IsUnpublishedByUser, isUnpublishedByUser)
            .SetProperty(p => p.AdStatus, (AdStatuses)adStatusId)) > 0;

    /// <summary>
    /// Обновление Статуса Объвлений Юзера на УДАЛЕНО и запись времени этого события 
    /// </summary>
    /// <param name="senderId">Id Юзера</param>
    /// <param name="Deleted">C.MoscowDateTime</param>
    /// <returns>true or False</returns>
    public static bool UpdateNotFinishedAdsToDeleted(this IAppDbContext context, int senderId) => context.Query<Ad>()
        .Where(w => w.SenderId == senderId && new[] { AdStatuses.Draft, AdStatuses.Published, AdStatuses.Expired }.Contains(w.AdStatus))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.AdStatus, AdStatuses.Deleted)
            .SetProperty(p => p.Deleted, C.MoscowDateTime)) > 0;

    /// <summary>
    /// Метод отбора для блока Похожие объявления
    /// </summary>
    /// <param name="isBuy"></param>
    /// <param name="cityId"></param>
    /// <returns></returns>
    public static List<Ad> GetAdsLike(this IAppDbContext context, bool? isBuy = null, int? cityId = null) => [.. context.Query<Ad>()
        .Where(w =>
            w.AdStatus == AdStatuses.Published &&
            w.ModerateResult == ModerateResults.Accepted &&
            w.ActiveToDate >= C.MoscowDateTime &&
            w.AvailableForAllUsers && // отобрать все Объявления со статусом => ОПУБЛИКОВАНО и @Now =< ActiveToDate
            (isBuy == null || w.IsBuy == isBuy) &&
            (cityId == null || w.CityId == cityId))];

    /// <summary>
    /// удаление 1-го объявления по adId
    /// </summary>
    public static bool DeleteAd(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// удаление всех объявлений пользователя в статусе
    /// </summary>
    public static bool DeleteAds(this IAppDbContext context, int senderId, AdStatuses adStatus) => context.Query<Ad>()
        .Where(w => w.SenderId == senderId && w.AdStatus == adStatus)
        .ExecuteDelete() > 0;

    /// <summary>
    /// изменение статуса всех черновиков пользователя на удалено
    /// </summary>
    /// <param name="id">CurrentUserId</param>
    /// <returns></returns>
    public static bool UpdateAdsDraftToDeleted(this IAppDbContext context, int senderId) => context.Query<Ad>()
        .Where(w => w.SenderId == senderId && w.AdStatus == AdStatuses.Draft)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.AdStatus, AdStatuses.Deleted)
            .SetProperty(p => p.Deleted, C.MoscowDateTime)) > 0;

    public static bool UpdateAdDescriptionDeliveryAddress(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Description, (string)null)
            .SetProperty(p => p.DeliveryAddress, (string)null)) > 0;

    /// <summary>
    /// Установить в TRUE признак того 
    /// что отправка письма Админу о новом объявлении состоялась
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="adId">ID объявления </param>
    /// <returns></returns>
    public static bool UpdateAdSendMailSupportEmail(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.SendMailSupportEmail, true)
        ) > 0;


    #region вычисление суммы не просмотренных Историй сделок Ad.IsReadDealsHistory

    /// <summary>
    /// вычисление суммы не просмотренных Историй сделок Ad.IsReadDealsHistory 
    /// </summary>
    /// <param name="senderId">user ID</param>
    /// <returns>Count Ads</returns>
    public static int GetAdUnreadDealsHistoryCount(this IAppDbContext context, int senderId) => context.Query<Ad>()
        .Where(w => w.ShowInDealsHistory)
        .Where(w => w.IsReadDealsHistory == null || w.IsReadDealsHistory == false)
        .Where(w => w.Offers.Any(o => o.ContractStatus == ContractStatuses.Accepted))
        .Count(w => w.SenderId == senderId);

    // string query = "SELECT  COUNT(*)  FROM dbo.Ads INNER JOIN dbo.Offers ON dbo.Ads.Id = dbo.Offers.AdId " +
    //                " WHERE dbo.Ads.SenderId = @SenderId " +
    //                " AND (dbo.Ads.IsReadDealsHistory = 0 OR dbo.Ads.IsReadDealsHistory IS NULL) " +
    //                " AND dbo.Offers.ContractStatusId = " + (int)ContractStatuses.Accepted +
    //                " AND dbo.Ads.ShowInDealsHistory=1";

    /// <summary>
    /// update Историй сделок Ad.IsReadDealsHistory = 1
    /// </summary>
    /// <param name="senderId">user ID</param>
    /// <returns>True</returns>
    public static bool AdUpdateUnreadDealsHistory(this IAppDbContext context, int senderId) => context.Query<Ad>()
        .Where(w =>
            w.SenderId == senderId &&
            (w.IsReadDealsHistory == null || w.IsReadDealsHistory == false) &&
            w.Offers.Any(o => o.ContractStatus == ContractStatuses.Accepted)
        )
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsReadDealsHistory, true)) > 0;

    /// <summary>
    /// Обновление данных bool значение изменились ли данные Предложений
    /// </summary>
    /// <param name="adId">Id Объявления </param>
    /// <param name="isCrudOffers">bool значение изменились ли данные Предложений</param>
    /// <returns></returns>
    public static bool UpdateAdSetIsCrudOffers(this IAppDbContext context, int id, bool isCrudOffers) => context.Query<Ad>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsCrudOffers, isCrudOffers)) > 0;

    /// <summary>
    /// извлечь данных bool значение изменились ли данные Предложений для этого Объявления
    /// </summary>
    /// <param name="adId">Id Объявления </param>
    /// <param name="IsCrudOffers">bool значение изменились ли данные Предложений</param>
    /// <returns></returns>
    public static bool ReadIsCrudOffers(this IAppDbContext context, int adId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .Select(s => s.IsCrudOffers)
        .FirstOrDefault();

    /// <summary>
    /// Список Объявлений на основе поиска из dbo.AdProducts(Name) Полного наименования <br />
    /// учитыая запрос по слову поиска Целиком
    /// </summary>
    /// <param name="ids">Список Id Объявлений</param>
    /// <param name="adStatusId">список активных объявлений adStatusId: (int)AdStatuses.Published</param>
    /// <param name="citiesId">ВСе города или Список Id выбранных городов</param>
    /// <param name="isBuy">Любое или Продажа или Закупка </param>
    /// <param name="moderateResultId">Признак модерации Объявлений</param>
    /// <returns></returns>
    public static List<Ad> GetAdsForSearchPageToAdProductName(this IAppDbContext context, List<int> ids, int? adStatusId, List<int>? citiesId = null, bool? isBuy = null, int? moderateResultId = null)
    {
        var query = context.Query<Ad>()
            .Where(w => ids.Contains(w.Id))
            .Where(w => citiesId == null || citiesId.Contains((int)w.CityId))
            .Where(w => isBuy == null || w.IsBuy == isBuy)
            .Where(w => moderateResultId == null || w.ModerateResult == (ModerateResults)moderateResultId);

        query = adStatusId switch
        {
            (int)AdStatuses.Published => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate > C.MoscowDateTime),
            (int)AdStatuses.Expired => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate < C.MoscowDateTime),
            _ => query.Where(w => w.AdStatus == (AdStatuses)adStatusId)
        };

        return [.. query];
    }

    #endregion

    public static List<Ad> GetAdsForSearchPageWordAndIdS(this IAppDbContext context, List<string> categoriesIdx, int? adStatusId, List<int>? citiesId = null, bool? isBuy = null, int? moderateResultId = null)
    {
        var query = context.Query<Ad>()
            .Where(w => citiesId == null || citiesId.Contains((int)w.CityId))
            .Where(w => isBuy == null || w.IsBuy == isBuy)
            .Where(w => moderateResultId == null || w.ModerateResult == (ModerateResults)moderateResultId)
            .Where(w => w.Products.Any(a => categoriesIdx.Contains(a.OkdpCategoryIdx)));

        query = adStatusId switch
        {
            (int)AdStatuses.Published => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate > C.MoscowDateTime),
            (int)AdStatuses.Expired => query.Where(w => w.AdStatus == AdStatuses.Published && w.ActiveToDate < C.MoscowDateTime),
            _ => query.Where(w => w.AdStatus == (AdStatuses)adStatusId)
        };

        return [.. query];
    }

    /// <summary>
    /// Похожие ОБЪЯВЛЕНИЯ по всем городам Одного Региона и  по productCategoryId
    /// </summary>
    ///  20230816 krakoss 
    /// <param name="isBuy"></param>
    /// <param name="CityIdS"></param>
    /// <param name="productCategoryIdx"></param>
    /// <returns></returns>
    public static List<Ad> GetAdsLikeCityIdS(this IAppDbContext context, bool isBuy, List<int> cityIdS) => [.. context.Query<Ad>()
        .Where(w => w.AdStatus == AdStatuses.Published && w.ModerateResult == ModerateResults.Accepted && w.ActiveToDate >= C.MoscowDateTime && w.AvailableForAllUsers) // отобрать все Объявления со статусом => ОПУБЛИКОВАНО и @Now =< ActiveToDate
        .Where(w => w.IsBuy == isBuy && cityIdS.Contains((int)w.CityId))];

    /// <summary>
    /// Количество участников Показать (Скрыть)
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="offersVisibleToOtherUsers">Количество участников Показать (Скрыть) 1 или 0 (да или нет) </param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdeteAdOffersVisibleToOtherUsers(this IAppDbContext context, int adId, int offersVisibleToOtherUsers) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.OffersVisibleToOtherUsers, offersVisibleToOtherUsers == 1)) > 0;


    /// <summary>
    /// Скрыть просмотр поступивших предложений
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="closeOffers">Скрыть просмотр поступивших предложений 1 или 0 (да или нет) </param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdeteAdCloseOffers(this IAppDbContext context, int adId, int closeOffers) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.CloseOffers, closeOffers == 1)) > 0;

    /// <summary>
    /// Сохранить данные о Дате при переходе к странице /Ads/EditAd со страницы /Ads/NewAdFinalStep
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="ActiveToDate">ActiveToDate</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdeteAdActiveToDate(this IAppDbContext context, int adId, DateTime _activeToDate) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e.SetProperty(p => p.ActiveToDate, _activeToDate)) > 0;


    public static List<Ad> GetDoubleAds(this IAppDbContext context, List<int> adStatusIds, int senderId) => [.. context.Query<Ad>().Where(w => adStatusIds.Contains((int)w.AdStatus) && w.SenderId == senderId)];

    /// <summary>
    ///  Создание списка Завершенных Объявлений но у котрых не истек срок в 21 дней после публикации Одного Юзера для проверки на дубликат
    /// </summary>
    /// <param name="adStatusesExpired">(int)AdStatuses.Expired</param>
    /// <param name="senderId">userId</param>
    /// <returns> List<Ad></returns>
    /// <exception cref="Exception"></exception>
    public static List<Ad> GetDoubleAdsExpired(this IAppDbContext context, int adStatusesExpired, int senderId) => [.. context.Query<Ad>()
        .Where(w =>
            w.SenderId == senderId &&
            (int)w.AdStatus == adStatusesExpired &&
            EF.Functions.DateDiffDay(w.DateOfPosting, C.MoscowDateTime) < 21)];

    /// <summary>
    ///  изменение  AdStatusId(статуса) Объявления
    /// </summary>
    /// <param name="adId">Int Id Объявления в таблице Ads</param>
    /// <param name="adStatusId">Int AdStatusId полученный из Enum AdStatuses</param>
    /// <returns></returns>
    public static bool AdStatusUpdate(this IAppDbContext context, int adId, int adStatusId) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.AdStatus, (AdStatuses)adStatusId)) > 0;

    /// <summary>
    /// Подготовка списка Объявлений для сброса по времени <br />Ч + C.ChtHourOffer:C.ChtMinuteOffer <br />
    /// у которых закончился период ответа на запрос по предложению
    /// </summary>
    /// <param name="adStatusId">ожидает подтверждения Kонтракта ContractWait=6</param>
    /// <param name="dateClosed">время изменения статуса Предложения на ContractStatusId == 0</param>
    /// <returns></returns>
    public static List<Ad> AdDateClosed(this IAppDbContext context, int adStatusId, DateTime dateClosed) => [.. context.Query<Ad>().Where(w => (int)w.AdStatus == adStatusId && w.SendRequesContract < dateClosed)];

    /// <summary>
    /// открыть просмотр цены поступивших предложений
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="closeOffers">открыть просмотр цены поступивших предложений 1 или 0 (да или нет) </param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool SetAdOpenPriceOffers(this IAppDbContext context, int adId, int openPriceOffers) => context.Query<Ad>()
        .Where(w => w.Id == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.OpenPriceOffers, openPriceOffers != 0)) > 0;

    /// <summary>
    /// отобрать все Объявления C.MoscowDateTime - DateOfPosting = 21 день
    /// </summary>
    /// <returns>List<Ad></returns>
    /// <exception cref="Exception"></exception>
    public static List<Ad> GetAdsPublishedForExpired(this IAppDbContext context) => [.. context.Query<Ad>()
        .Where(w =>
            (w.AdStatus == AdStatuses.Published || w.AdStatus == AdStatuses.Expired) &&
            w.DateOfPosting < C.MoscowDateTime.Date.AddDays(-21) &&
            w.CloseOffers &&
            !w.OpenPriceOffers)];

    /// <summary>
    /// отобрать все Объявления ActiveToDate < C.MoscowDateTime
    /// </summary>
    /// <param name="context"></param>
    /// <param name="adStatusId">adStatusId</param>
    /// <returns>List<Ad></returns>
    public static List<Ad> GetAdsNoPublished(this IAppDbContext context, int adStatusId) => [.. context.Query<Ad>()
        .Where(w => (int)w.AdStatus == adStatusId && w.ActiveToDate < C.MoscowDateTime)];

    /// <summary>
    /// отобрать все Объявления ActiveToDate < C.MoscowDateTime
    /// </summary>
    /// <param name="context"></param>
    /// <param name="adStatusId">adStatusId</param>
    /// <returns>List<Ad></returns>
    public static List<AdsViewModel> GetAdsViewModel(this IAppDbContext context, List<int> ids) => [.. context.Query<Ad>()
        .Where(w => ids.Contains(w.Id))
        .ProjectToType<AdsViewModel>()
        .ToList()];
}