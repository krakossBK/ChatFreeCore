using Mapster;
using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdSubScriptionExtensions
{
    /// <summary>
    /// Добавить данные о подписке 
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool SaveAdSubScription(this IAppDbContext context, AdSubScription adSubScription) => context
        .Store(adSubScription).Id > 0;

    /// <summary>
    /// Получить данные об AdSubScription по AdId 
    /// </summary>
    /// <returns>AdSubScription</returns>
    public static AdSubScription GetAdSubScription(this IAppDbContext context, int adId) => context.Query<AdSubScription>()
        .FirstOrDefault(w => w.AdId == adId);

    /// <summary>
    /// Удалить данные о подписке по AdId
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool DeleteAdSubScription(this IAppDbContext context, int adId) => context.Query<AdSubScription>()
        .Where(w => w.AdId == adId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удалить данные всех AdId
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool DeleteAllAdSubScription(this IAppDbContext context) => context.Query<AdSubScription>()
        .ExecuteDelete() > 0;

    /// <summary>
    /// Получить список объявлений для подписки  
    /// </summary>
    /// <returns>List<AdSubScription></returns>
    public static List<AdSubScriptionViewModel> GetListAdSubScriptions(this IAppDbContext context) => [.. context.Query<AdSubScription>()
        .ProjectToType<AdSubScriptionViewModel>()];
}