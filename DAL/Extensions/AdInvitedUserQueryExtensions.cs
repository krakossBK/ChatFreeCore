using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdInvitedUserQueryExtensions
{
    public static int AddInvitedUser(this IAppDbContext context, int adId, int userId) => context
        .Store(new AdInvitedUser { AdId = adId, UserId = userId }).Id;

    /// <summary>
    /// получить список List(int) Id приглашенных партнеров и пользователей 
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <returns>userIdS</returns>
    public static List<int> GetInvitedUsersIdS(this IAppDbContext context, int adId) => [.. context.Query<AdInvitedUser>()
        .Where(w => w.AdId == adId)
        .Select(s => s.UserId)];

    /// <summary>
    /// Добавить приглашенных пользователей
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="userIdS">Ids приглашенных пользователей</param>
    /// <returns></returns>
    public static bool AddInvitedUsers(this IAppDbContext context, int adId, List<int> userIdS)
    {
        if (userIdS.Count == 0)
            return true;

        foreach (int userId in userIdS)
            context.Store(new AdInvitedUser { AdId = adId, UserId = userId });

        return true;
    }

    //todo check ids
    public static List<AdInvitedUser> GetInvitedUsers(this IAppDbContext context, List<int>? adIds) => [.. context.Query<AdInvitedUser>().Where(w => adIds.Contains(w.AdId))];

    /// <summary>
    /// Получить список приглашенных пользователей
    /// </summary>
    /// <param name="context">this IAppDbContext context</param>
    /// <param name="userId">ИД Пользователя</param>
    /// <param name="adId">ИД Объявления</param>
    /// <returns>Ids приглашенных пользователей</returns>
    public static List<int> GetAdInvitedUsers(this IAppDbContext context,
                                              int? userId = null,
                                              int? adId = null) => [.. context.Query<AdInvitedUser>()
        .Where(w =>
            (userId == null || w.UserId == userId) &&
            (adId == null || w.AdId == adId))
        .Select(s => s.Id)];

    public static bool DeleteInvitedUsers(this IAppDbContext context, int adId, List<int> userId) => context.Query<AdInvitedUser>()
                                                                                                            .Where(w => w.AdId == adId && userId.Contains(w.UserId))
                                                                                                            .ExecuteDelete() > 0;

    /// <summary>
    /// Удалить данные по приглашенным для конкретного объявления 
    /// </summary>
    /// <param name="adId">Id Объвления</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteInvitedUsersToAd(this IAppDbContext context, int adId) => context.Query<AdInvitedUser>()
                                                                                              .Where(w => w.AdId == adId)
                                                                                              .ExecuteDelete() > 0;

    /// <summary>
    /// Признак того, что партнер выбран для оповещении по Объявлению.
    /// </summary>
    /// <param name="context">IAppDbContext</param>
    /// <param name="adId">adId</param>
    /// <param name="userId">userId</param>
    /// <returns>true OR false</returns>
    public static bool IsInvitedUser(this IAppDbContext context, int adId, int userId)
    {
        AdInvitedUser? isInvitedUser = context.Query<AdInvitedUser>()
            .Where(w => w.AdId == adId && userId == w.UserId)
            .SingleOrDefault();
        return isInvitedUser != null;
    }
}