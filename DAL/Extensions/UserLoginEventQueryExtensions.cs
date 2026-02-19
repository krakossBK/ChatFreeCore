using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserLoginEventQueryExtensions
{
    public static int AddUserLoginEvent(this IAppDbContext context, UserLoginEvent userLoginEvent) => context.Store(userLoginEvent).Id;

    public static List<UserLoginEvent> GetUserLoginEvents(this IAppDbContext context, int? userId = null, string? ip = null, string? browserName = null) => [..context.Query<UserLoginEvent>()
        .Where(w => userId == null || w.UserId == userId)
        .Where(w => ip == null && w.IP == ip)
        .Where(w => browserName == null && w.BrowserName == browserName)];

    public static bool IsLoggedIn(this IAppDbContext context, int userId, string ip, string browserName) => context.Query<UserLoginEvent>()
        .Any(w => w.UserId == userId && w.IP == ip && w.BrowserName == browserName);

    public static bool DeleteUserLoginEvent(this IAppDbContext context, int id) => context.Query<UserLoginEvent>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}