using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserSubScriptionQueryExtensions
{

    /// <summary>
    /// Добавить данные о подписке 
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool SaveUserSubScription(this IAppDbContext context, UserSubScription userSubScription) => context.Store(userSubScription).Id > 0;

    /// <summary>
    /// Получить данные об UserSubScription по EmailUserId 
    /// </summary>
    /// <returns>UserSubScription</returns>
    public static UserSubScription? GetUserSubScription(this IAppDbContext context, string emailUserId) => context.Query<UserSubScription>()
        .FirstOrDefault(f => f.EmailUserId == emailUserId);

    /// <summary>
    /// Получить данные об UserSubScription по EmailUserId  и по ID подписки
    /// </summary>
    /// <returns>UserSubScription</returns>
    public static UserSubScription? GetUserSubScription(this IAppDbContext context, string emailUserId, int id) => context.Query<UserSubScription>()
        .FirstOrDefault(f => f.EmailUserId == emailUserId && f.Id == id);

    /// <summary>
    /// Получить данные об <see cref="UserSubscriptionViewModel"/> по ID подписки
    /// </summary>
    /// <returns>UserSubScription</returns>
    public static UserSubscriptionViewModel GetUserSubScription(this IAppDbContext context, int id) => context.Query<UserSubScription>()
                                                                                                              .ProjectToType<UserSubscriptionViewModel>()
                                                                                                              .FirstOrDefault(f => f.Id == id);

    /// <summary>
    /// Получить данные обо всех  UserSubScription по UserId 
    /// </summary>
    /// <returns>List<UserSubScription></returns>
    public static List<UserSubScription>? GetAllUserSubScription(this IAppDbContext context, int userId) => [.. context.Query<UserSubScription>()
                                                                                                                       .Where(f => f.UserId == userId)];

    /// <summary>
    /// Получить данные обо всех  UserSubScription по UserId 
    /// </summary>
    /// <returns>List<UserSubScription></returns>
    public static List<UserSubscriptionViewModel>? GetAllSubScription(this IAppDbContext context, int userId) => [.. context.Query<UserSubScription>()
                                                                                                                            .Where(f => f.UserId == userId)
                                                                                                                            .ProjectToType<UserSubscriptionViewModel>()];

    /// <summary>
    /// Обновить данные о подписке 
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool UpdateUserSubScription(this IAppDbContext context, UserSubScription userSubScription) => context
        .UpdateVm(userSubScription);

    /// <summary>
    /// Удалить данные о подписке по EmailUserId
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool DeleteUserSubScription(this IAppDbContext context, string emailUserId) => context.Query<UserSubScription>()
        .Where(w => w.EmailUserId == emailUserId)
        .ExecuteDelete() > 0;

    /// <summary>
    ///  Удалить данные о подписке по Id
    /// </summary>
    /// <param name="context">IAppDbContext contex</param>
    /// <param name="emailUserId"> string emailUserId</param>
    /// <param name="id">ID подписки в таблице</param>
    /// <returns>True OR False</returns>
    public static bool DeleteUserSubScription(this IAppDbContext context, string emailUserId, int id) => context.Query<UserSubScription>()
        .Where(w => w.EmailUserId == emailUserId && w.Id == id)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Получить список пользователей кто осуществил подписку  
    /// </summary>
    /// <returns>List<UserSubScription></returns>
    public static List<UserSubScription> GetListUserSubScriptions(this IAppDbContext context) => [.. context.Query<UserSubScription>()];

    /// <summary>
    /// для проверки на уникальный EMAIL
    /// </summary>
    /// <param name="email"> EmailSubScription</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool EmailSubScriptionUnique(this IAppDbContext context, string email) => context.Query<UserSubScription>()
        .Any(w => w.EmailUserId == email);

    /// <summary>
    /// добавить время последней отправки писем на почту
    /// </summary>     
    /// <param name="email"> EmailSubScription</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdateLastSubScriptionUnique(this IAppDbContext context, string email) => context.Query<UserSubScription>()
        .Where(w => w.EmailUserId == email)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.LastSendSubScription, C.MoscowDateTime)) > 0;
}