using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserFavoriteAdQueryExtension
{
    public static int AddFavoriteAd(this IAppDbContext context, int userId, int adId, DateTime created) => context
        .Store(new UserFavoriteAd { UserId = userId, AdId = adId, Created = created }).Id;

    /// <summary>
    /// проверить есть ли уже в избранном у этого Юзера данное Объявление
    /// </summary>
    /// <param name="userId">user Id</param>
    /// <param name="adId">ad Id</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool IsInFavorites(this IAppDbContext context, int userId, int adId) => context.Query<UserFavoriteAd>()
        .Any(a => a.UserId == userId && a.AdId == adId);

    public static bool DeleteFavoriteAd(this IAppDbContext context, int userId, int adId) => context.Query<UserFavoriteAd>()
        .Where(w => w.UserId == userId && w.AdId == adId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Получить значние Count по Объявлению в Избранном
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <returns>Count - значение</returns>
    /// <exception cref="Exception"></exception>
    public static int CountFavoriteAd(this IAppDbContext context, int adId) => context.Query<UserFavoriteAd>()
        .Count(w => w.AdId == adId);
}