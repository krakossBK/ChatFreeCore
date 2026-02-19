using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class TelegramBotGeneralDataQueryExtensions
{
    /// <summary>
    /// Добавление LastId
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="lastId">long lastId</param>
    /// <returns>true OR false</returns>
    public static bool UpdateLastIdTelegramBot(this IAppDbContext context, long lastId) => context.Query<TelegramBotGeneralData>()
        .Where(w => w.Id == 1)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.LastId, lastId)) > 0;

    /// <summary>
    /// Получить данные о LastId
    /// </summary>
    /// <returns></returns>
    public static long GetLastIdTelegramBot(this IAppDbContext context) => context.Query<TelegramBotGeneralData>()
        .Select(s => s.LastId)
        .FirstOrDefault();
}