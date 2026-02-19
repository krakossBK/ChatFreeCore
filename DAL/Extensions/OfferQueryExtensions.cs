using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class OfferQueryExtensions
{
    public static Task<Offer?> GetOffer(this IAppDbContext context, int offerId) => context.Query<Offer>()
        .FirstOrDefaultAsync(o => o.Id == offerId);

    public static Task<T?> GetOffer<T>(this IAppDbContext context, int offerId) => context.Query<Offer>()
        .Include(e=>e.Ad).ThenInclude(e=>e.Sender)
        .Where(w => w.Id == offerId)
        .ProjectToType<T>()
        .FirstOrDefaultAsync();

    public static IQueryable<Offer> GetOffers(
        this IAppDbContext context,
        List<int>? ids = null,
        List<int>? adIds = null,
        int? senderId = null,
        int? offerStatusId = null,
        List<int>? offerStatusIds = null,
        int? contractStatusId = null,
        int? adId = null,
        DateTime? activeUntilDateBefore = null,
        int? moderateResultId = null,
        DateTime? dateClosed = null)
    {
        var now = C.MoscowDateTime;
        var query = context.Query<Offer>();

        if (ids != null && ids.Count != 0)
            query = query.Where(w => ids.Contains(w.Id));

        if (adIds != null && adIds.Count != 0)
            // query += " and AdId in (" + string.Join(", ", adIds) + ")";
            query = query.Where(w => adIds.Contains(w.AdId));

        if (adId.HasValue)
            //     query += " and AdId = " + adId;
            query = query.Where(w => w.AdId == adId);
        if (senderId.HasValue)
            //     query += " and SenderId = " + senderId.Value;
            query = query.Where(w => w.SenderId == senderId);

        if (offerStatusId.HasValue)
            //     query += " and OfferStatusId = " + offerStatusId.Value;
            query = query.Where(w => w.OfferStatus == (OfferStatuses)offerStatusId);

        if (offerStatusIds != null && offerStatusIds.Count != 0)
            // query += $" and OfferStatusId in ({string.Join(", ", offerStatusIds)})";
            query = query.Where(w => offerStatusIds.Contains((int)w.OfferStatus));

        if (contractStatusId.HasValue)
            // query += " and ContractStatusId = " + contractStatusId.Value;
            query = query.Where(w => w.ContractStatus == (ContractStatuses)contractStatusId);

        if (activeUntilDateBefore.HasValue)
            // query += " and ActiveUntilDate < @ActiveUntilDateBefore";
            query = query.Where(w => w.ActiveUntilDate < activeUntilDateBefore);

        if (dateClosed.HasValue)
            // query += " and SendContractDate < @SendContractDate";
            query = query.Where(w => w.SendContractDate < dateClosed);

        if (moderateResultId.HasValue)
            // query += $" and ModerateResultId = {moderateResultId.Value}";
            query = query.Where(w => (int)w.ModerateResult == moderateResultId);

        string _query = query.ToString();

        return query;
    }

    public static IQueryable<Offer> GetOffersFromUser(this IAppDbContext context, int senderId, bool? isBuy = null)
    {
        var query = context.Query<Offer>().Where(w => w.SenderId == senderId);

        if (isBuy.HasValue)
            //query += " and a.IsBuy = " + (isBuy.Value ? "1" : "0");
            query = query.Where(w => w.Ad.IsBuy == isBuy);

        return query;
    }


    /// <summary>
    /// Сумма FileSize всех файлов одного Предложения по Объявлению
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="offerId">Id Предложения</param>
    /// <param name="fileStatus">Статус файла предложения</param>
    /// <returns>INT сумма (число байт) всех файлов</returns>
    public static long SumFileSizeOfferId(this IAppDbContext context, int adId, int offerId, int fileStatus) => context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId && (int)w.FileStatus == fileStatus)
        .Sum(s => s.FileSize);


    public static List<OfferViewModel> GetOffersForModeration(this IAppDbContext context) => [.. context.Query<Offer>()
        .Where(w => w.ModerateResult == ModerateResults.NotChecked)
        .ProjectToType<OfferViewModel>()];


    /// <summary>
    /// Предложение по которому заключили контракт
    /// </summary>
    /// <param name="contractStatusId">Контракт отправлен ContractStatus.Accepted (Контракт заключен) == 2 </param>
    /// <param name="adId">adId</param>
    /// <returns>Offer</returns>
    public static Offer OfferAdStatusAccepted(this IAppDbContext context, int contractStatusId, int adId) => context.Query<Offer>()
        .FirstOrDefault(w => (int)w.ContractStatus == contractStatusId && w.AdId == adId);

    /// <summary>
    /// Получает истекшие предложения по активным объявления, по которым нужно отправить сообщение, что предложение истекло
    /// </summary>
    /// <returns>List<Offer></returns>
    public static List<Offer> GetExpiredOffersForActiveAdsForSendMessage(this IAppDbContext context) => [.. context.Query<Offer>()
        .Include(e => e.Ad)
        .Where(w => new[] { OfferStatuses.Published, OfferStatuses.Expired }.Contains(w.OfferStatus) &&
                    w.ActiveUntilDate < DateTime.UtcNow &&
                    w.IsSendedExpiredMessage == false &&
                    w.Ad.AdStatus == AdStatuses.Published &&
                    w.Ad.ActiveToDate > DateTime.UtcNow)];

    public static int AddOffer(this IAppDbContext context, Offer offer) => context.Store(offer).Id;
    
    public static int AddOfferAsync(this IAppDbContext context, Offer offer) => context.StoreAsync(offer).Id;

    public static bool UpdateOffer(this IAppDbContext context, Offer offer) => context.UpdateVm(offer);

    public static bool ChangeOfferContractStatus(this IAppDbContext context, int offerId, int contractStatusId, DateTime sendContractDate) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ContractStatus, (ContractStatuses)contractStatusId)
            .SetProperty(p => p.SendContractDate, sendContractDate)
        ) > 0;

    public static bool UpdateOfferModerateResult(this IAppDbContext context, int offerId, int moderateResultId) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, (ModerateResults)moderateResultId)) > 0;

    /// <summary>
    /// Запись в таблицу  dbo.Offers состояния => Контракт принят == (Accepted = 2)
    /// </summary>
    /// <param name="offerId">Id предложения при подтверждении контракта</param>
    /// <param name="contractSendDate">DateTime.UtcNow при подтверждении контракта</param>
    /// /// <param name="currencyRateToAccepted">текущий курс валюты</param>
    /// <returns></returns>
    public static bool UpdateOfferContractSendDate(this IAppDbContext context, int offerId, DateTime contractSendDate, double CurrencyRateToAccepted) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ContractSendDate, contractSendDate)
            .SetProperty(p => p.CurrencyRateToAccepted, CurrencyRateToAccepted)
            .SetProperty(p => p.SendContractDate, (DateTime?)null)) > 0;

    public static bool UpdateOfferSetIsSendedExpiredMessage(this IAppDbContext context, int offerId, bool isSendedExpiredMessage) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsSendedExpiredMessage, isSendedExpiredMessage)) > 0;

    /// <summary>
    /// Автоматически при загрузке сайта Пользователем <br />
    /// Переводит статус предложений в истекшие <br />
    /// возьмем истекшие (по ActiveUntilDate) предложения в статусе Published
    /// </summary>
    /// <param name="offerIds">offerIds все предложения</param>
    /// <param name="offerStatusId">(int)OfferStatuses.Expired) == 4 (Истек срок действия)</param>
    /// <returns>True OR False</returns>
    public static bool UpdateOffersSetOfferStatus(this IAppDbContext context, List<int> offerIds, int offerStatusId) => context.Query<Offer>()
        .Where(w => offerIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.OfferStatus, (OfferStatuses)offerStatusId)) > 0;

    public static bool UpdateOfferSetIsSendedExpiredMessage(this IAppDbContext context, List<int> offerIds, bool isSendedExpiredMessage) => context.Query<Offer>()
        .Where(w => offerIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsSendedExpiredMessage, isSendedExpiredMessage)) > 0;

    public static bool UpdateOfferActiveUntilDate(this IAppDbContext context, int id, DateTime date, int offerStatusId) => context.Query<Offer>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ActiveUntilDate, date)
            .SetProperty(p => p.OfferStatus, (OfferStatuses)offerStatusId)
            .SetProperty(p => p.Modified, DateTime.UtcNow)) > 0;

    public static bool DeleteOffer(this IAppDbContext context, int id) => context.Query<Offer>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    public static bool UpdateOfferDoNotShowInDealsHistory(this IAppDbContext context, int offerId) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ShowInDealsHistory, false)) > 0;

    public static bool UpdateOffersDoNotShowInDealsHistory(this IAppDbContext context, List<int> offerIds) => context.Query<Offer>()
        .Where(w => offerIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ShowInDealsHistory, false)) > 0;

    /// <summary>
    /// Обновление Статуса Предложений Юзера на УДАЛЕНО <br />
    /// OfferStatusId = (int)OfferStatuses.Deleted <br />
    /// кроме Предложений со статусом ContractStatus ==  Accepted = 2 (Контракт принят),
    /// </summary>
    /// <param name="senderId">ID Юзера</param>
    /// <returns>true OR False</returns>
    public static bool UpdateNotFinishedOffersToDeleted(this IAppDbContext context, int senderId) => context.Query<Offer>()
        .Where(w =>
            w.SenderId == senderId &&
            w.ContractStatus != ContractStatuses.Accepted &&
            new[] { OfferStatuses.Draft, OfferStatuses.Published, OfferStatuses.Expired }.Contains(w.OfferStatus)
        )
        .ExecuteUpdate(e => e
            .SetProperty(p => p.OfferStatus, OfferStatuses.Deleted)) > 0;

    /// <summary>
    /// получение  данных  о сохраненном курсе валюты при условии  Контракт принят Accepted = 2,
    /// </summary>
    /// <param name="adId">Id Закупки</param>
    /// <param name="contractStatusId">(int)ContractStatuses.Accepted => 2 </param>
    /// <returns>CurrencyRateToAccepted => курс валюты на момент заключения контракта </returns>
    public static double? GetCurrencyRateToAccepted(this IAppDbContext context, int adId, int contractStatusId) => context.Query<Offer>()
        .SingleOrDefault(e => e.AdId == adId && e.ContractStatus == (ContractStatuses)contractStatusId)
        ?.CurrencyRateToAccepted;

    /// <summary>
    /// Автоматически в 0 часов 10 минут <br />
    /// Переводит статус Контракта == Контракт не отправлен <br />
    /// </summary>
    /// <param name="offerIds">offerIds все предложения</param>
    /// <param name="contractStatusId">(int)ContractStatusId.NotSent) == 0 (Контракт не отправлен)</param> 
    /// <returns>True OR False</returns>
    public static bool UpdateOffersSetContractStatus(this IAppDbContext context, List<int> offerIds, int contractStatusId) => context.Query<Offer>()
        .Where(w => offerIds.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.SendContractDate, (DateTime?)null)
            .SetProperty(p => p.ContractStatus, (ContractStatuses)contractStatusId)) > 0;

    /// <summary>
    /// Обновление статуса на Удалено из общего списка для тех предложений по которым заключен Контракт
    /// </summary>
    /// <param name="offerId">ID предложения по которому заключен Контракт</param>
    /// <returns></returns>
    public static bool UpdateContractStatusesAccepted(this IAppDbContext context, int offerId) => context.Query<Offer>()
        .Where(w => w.Id == offerId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.OfferStatus, OfferStatuses.RemovedFromGeneralList)) > 0;

    /// <summary>
    /// вычисление суммы не просмотренных Историй сделок Offer.IsReadDealsHistory 
    /// </summary>
    /// <param name="senderId">user ID</param>
    /// <returns>Count Offers</returns>
    public static int GetOfferUnreadDealsHistoryCount(this IAppDbContext context, int senderId) => context
        .Query<Offer>()
        .Where(w => w.IsReadDealsHistory == false || w.IsReadDealsHistory == null)
        .Count(w =>
            w.SenderId == senderId &&
            w.ContractStatus == ContractStatuses.Accepted &&
            w.ShowInDealsHistory);

    /// <summary>
    /// update Offer.IsReadDealsHistory = 1
    /// </summary>
    /// <param name="senderId">user ID</param>
    /// <returns>True</returns>
    public static bool OfferUpdateUnreadDealsHistory(this IAppDbContext context, int senderId) => context.Query<Offer>()
        .Where(w =>
            w.SenderId == senderId &&
            w.ContractStatus == ContractStatuses.Accepted &&
            w.ShowInDealsHistory &&
            (w.IsReadDealsHistory == null || w.IsReadDealsHistory == false)
        )
        .ExecuteUpdate(e => e.SetProperty(p => p.IsReadDealsHistory, true)) > 0;

    /// <summary>
    /// Подготовка списка Предложений для сброса по времени <br />Ч + C.ChtHourOffer:C.ChtMinuteOffer <br />
    /// у которых закончился период ответа на запрос по предложению
    /// </summary>
    /// <param name="contractStatusId">Контракт отправлен Sent = 1</param>
    /// <param name="dateClosed">время изменения статуса Предложения на ContractStatusId == 0</param>
    /// <returns></returns>
    public static List<Offer> OffersDateClosed(this IAppDbContext context, int contractStatusId, DateTime dateClosed) => [.. context.Query<Offer>().Where(w => w.ContractStatus == (ContractStatuses)contractStatusId && w.SendContractDate < dateClosed)];

    /// <summary>
    /// Проверка Предложения на уникальность 
    /// </summary>
    /// <param name="adId">id объявления </param>
    /// <param name="senderId">id Юзера подвашего предложение</param>
    /// <param name="ct"> CancellationToken cancellationToken</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<bool> GetOfferUnique(this IAppDbContext context, int adId, int senderId, CancellationToken ct) => await context.Query<Offer>()
        .AnyAsync(w => w.AdId == adId && w.SenderId == senderId, ct);

    /// <summary>
    /// Подготовка Предложения для сброса по Offer.AdId <br />
    /// у которых закончился период ответа на запрос по предложению
    /// </summary>
    /// <param name="contractStatusId">Контракт отправлен ContractStatus.Declined (Контракт отменен) == 3 </param>
    /// <param name="adId">adId</param>
    /// <returns>Offer</returns>
    public static Offer? OffersAdStatusesContractWait(this IAppDbContext context, int contractStatusId, int adId) => context.Query<Offer>()
        .FirstOrDefault(e => e.AdId == adId && e.ContractStatus == (ContractStatuses)contractStatusId);

    /// <summary>
    /// Создать запись о том что организатор Объявления открыл для просмотра Предложение 
    /// </summary>
    /// <param name="context">IAppDbContext</param>
    /// <param name="userId">CurrentUserId - организатор Объявления</param>
    /// <param name="offerId"> Id Предложения </param>
    /// <param name="created">Дата по МСК просмотра </param>
    /// <returns></returns>
    public static int AddOfferIsViewed(this IAppDbContext context, int userId, int offerId, DateTime created) => context
        .Store(new OfferView { OfferId = offerId, UserId = userId, Created = created }).Id;
}