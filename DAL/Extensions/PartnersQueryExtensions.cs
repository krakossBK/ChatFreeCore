using ChatFreeCore.Models.Enums;
using ChatFreeCore.Models.Partners;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class PartnersQueryExtensions
{
    public static int AddPartner(this IAppDbContext context, Partner partner) => context.Store(partner).Id;

    public static List<Partner> GetPartners(this IAppDbContext context) => context.Query<Partner>().ToList();

    /// <summary>
    /// Запрос о статусе Партнера 
    /// </summary>
    /// <param name="userId">ID текущего пользователя</param>
    /// <param name="clientId">ID партнера</param>
    /// <returns>INT PartnerStatus (или отправлен запрос или есть партнер</returns>
    public static int GetPartnerStatus(this IAppDbContext context, int userId, int clientId) => context.Query<Partner>()
        .Where(w => w.UserId == userId && w.ClientId == clientId)
        .Select(s => (int)s.PartnerStatusId)
        .FirstOrDefault();

    public static Partner GetPartnerStatusEx(this IAppDbContext context, int userId, int clientId, out bool isInvitation)
    {
        var sent = context.Query<Partner>()
        .Where(w => (w.UserId == userId && w.ClientId == clientId) || (w.UserId == clientId && w.ClientId == userId));

        if (sent.FirstOrDefault(v => v.ClientId == userId) != null) isInvitation = true;
        else isInvitation = false;

        return sent.ToList().FirstOrDefault();
    }

    public static bool UpdatPartner(this IAppDbContext context, Partner partner) => context.Query<Partner>()
        .Where(w => w.Id == partner.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.PartnerStatusId, partner.PartnerStatusId)
            .SetProperty(p => p.ClientId, partner.ClientId)
            .SetProperty(p => p.UserId, partner.UserId)) > 0;

    /// <summary>
    ///  Обновление данных по запросу на добавление в Партнеры Закрытый Профиль
    /// </summary>
    public static bool UpdatePartnerCloseProfile(this IAppDbContext context, int userId, int clientId, int partnerStatus) => context.Query<Partner>()
        .Where(w => w.UserId == userId && w.ClientId == clientId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.PartnerStatusId, partnerStatus)) > 0;

    /// Удаление данных из списка  партнеров по ID
    public static bool DeletePartnerId(this IAppDbContext context, int id) => context.Query<Partner>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    /// <summary>
    /// запрос на существование ВСТРЕЧНОГО ЗАПРОСА от пользователя к Текущему в системе
    /// </summary>
    /// <param name="userId">userId ТЕКУЩЕГО пользователя в таблице RegularClients </param>
    /// <param name="counteragentId">counteragentId Возможный партнер в таблице RegularClients </param>
    /// <returns>Trye OR False</returns>
    public static bool ExistReguestCounteragentUser(this IAppDbContext context, int counteragentId, int userId) => context.Query<Partner>()
        .Any(w => w.UserId == counteragentId && w.ClientId == userId);

    public static bool IsPartner(this IAppDbContext context, int userId, int clientId) => context.Query<Partner>()
        .Any(w => (w.UserId == userId && w.ClientId == clientId || w.UserId == clientId && w.ClientId == userId) && w.PartnerStatusId == 3);
    
    public static bool DeletePartner(this IAppDbContext context, int userId, int clientId) => context.Query<Partner>()
        .Where(w => (w.UserId == userId && w.ClientId == clientId) || (w.UserId == clientId && w.ClientId == userId))
        .ExecuteDelete() > 0;

    /// <summary>
    /// получить данные из таблицы dbo.companions по запросу userId и clientId
    /// </summary>
    /// <param name="userId">Id ЮЗЕРА </param>
    /// <param name="clientId">Id Друга Собеседника</param>
    /// <returns>данные из таблицы dbo.Partners</returns>
    /// <exception cref="Exception"></exception>
    public static Partner? GetRoomName(this IAppDbContext context, int userId, int clientId) => context.Query<Partner>()
        .FirstOrDefault(w => w.UserId == userId && w.ClientId == clientId);
}