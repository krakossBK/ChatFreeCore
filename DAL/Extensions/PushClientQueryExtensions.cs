using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

// https:// stackoverflow.com/questions/51521574/web-notification-push-subscription-what-to-do-with-auth
public static class PushClientQueryExtensions
{
    public static bool SavePushClient(this IAppDbContext context, PushClient pushClient) => context.Store(pushClient).Id > 0;

    public static string? GetPushSubscriptionJson(this IAppDbContext context, string client) => context.Query<PushClient>()
        .FirstOrDefault(w => w.Client == client)
        ?.Subscription;

    public static List<PushClient> GetPushClients(this IAppDbContext context) => context.Query<PushClient>().ToList();

    public static bool GetPushClient(this IAppDbContext context, string endpoint) => context.Query<PushClient>()
        .Any(a => a.Endpoint == endpoint);

    public static List<PushClient> AllPushSubscriptionsJson(this IAppDbContext context, string client) => context.Query<PushClient>()
        .Where(w => w.Client == client)
        .ToList();

    /// <summary>
    ///  удаление данных о подписке в определенном браузере 
    /// </summary>
    /// <param name="client">Id пользователя</param>
    /// <param name="endpoint">Точка доступа</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteClient(this IAppDbContext context, string client, string endpoint) => context.Query<PushClient>()
        .Where(w => w.Endpoint == endpoint && w.Client == client)
        .ExecuteDelete() > 0;


    public static bool DeletePushId(this IAppDbContext context, int id) => context.Query<PushClient>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;


    /// <summary>
    /// Обновить данные по подписке 
    /// </summary>
    /// <param name="old_endpoint">old_endpoint</param>
    /// <param name="new_subscription">new_subscription</param>
    /// <param name="new_endpoint">new_endpoint</param>
    /// <param name="new_p256dh">new_p256dh</param>
    /// <param name="new_auth">new_auth</param>
    /// <returns>True OR False</returns>
    public static bool UpdatePushClient(this IAppDbContext context, string old_endpoint, string new_subscription, string new_endpoint, string new_p256dh, string new_auth) => context.Query<PushClient>()
        .Where(w => w.Endpoint == old_endpoint)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Subscription, new_subscription)
            .SetProperty(p => p.Endpoint, new_endpoint)
            .SetProperty(p => p.P256DH, new_p256dh)
            .SetProperty(p => p.Auth, new_auth)) > 0;

    /// <summary>
    /// Обновить данные по подоставке сообщения
    /// </summary>
    /// <param name="endpoint">endpoint</param>
    /// <returns>True OR False</returns>
    public static bool UpdatePushClientAuthOk(this IAppDbContext context, string endpoint) => context.Query<PushClient>()
        .Where(w => w.Endpoint == endpoint)
        .ExecuteUpdate(e => e.SetProperty(p => p.Auth, "Ok")) > 0;

    public static PushClient? GetPushClientAuthOk(this IAppDbContext context, string endpoint) => context.Query<PushClient>()
        .FirstOrDefault(e => e.Endpoint == endpoint);
}