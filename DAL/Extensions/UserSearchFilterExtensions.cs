using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserSearchFilterExtensions
{
    /// <summary>
    /// Получение данных по возрастанию NameSearchFilter
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="userId">userId UserSearchFilterViewModel</param>
    /// <returns>List<UserSearchFilterViewModel></returns>
    public static List<UserSearchFilterViewModel> GetUserSearchFilters(this IAppDbContext context, int userId)
        => [.. context.Query<UserSearchFilter>()
                      .Where(w => w.UserId == userId)
                      .OrderBy(o => o.NameSearchFilter)
                      .ProjectToType<UserSearchFilterViewModel>()];

    /// <summary>
    /// Получение данных ID 
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="id">ID UserSearchFilterViewModel</param>
    /// <returns>UserSearchFilter</returns>
    public static UserSearchFilterViewModel GetUserSearchFilterID(this IAppDbContext context, int id)
        => context.Query<UserSearchFilter>()
        .ProjectToType<UserSearchFilterViewModel>()
        .FirstOrDefault(f => f.Id == id);

    /// <summary>
    /// Добавление новой записи
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="userSearchFilter">UserSearchFilter userSearchFilter</param>
    /// <returns>Id созданного фильтра</returns>
    public static int AddUserSearchFilter(this IAppDbContext context, UserSearchFilter userSearchFilter)
        => context.Store(userSearchFilter).Id;

    /// <summary>
    /// Изменение записи
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="userSearchFilter">UserSearchFilter userSearchFilter</param>
    /// <returns>true OR false</returns>
    public static bool UpdateUserSearchFilter(this IAppDbContext context, UserSearchFilter userSearchFilter)
        => context.UpdateVm(userSearchFilter);

    /// <summary>
    /// Удаление записи
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="id">ID UserSearchFilter</param>
    /// <returns>true OR false</returns>
    public static bool DeleteUserSearchFilter(this IAppDbContext context, int id)
        => context.Query<UserSearchFilter>()
                  .Where(w => w.Id == id)
                  .ExecuteDelete() > 0;
}