using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.UserBlackLists;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserBlackListQueryExtensions
{
    /// <summary>
    /// Добавление записи в черный список пользователей.
    /// </summary>
    /// <param name="entity">Сущность записи.</param>
    /// <returns>Идентификатор новой записи.</returns>
    /// <exception cref="Exception">Исключение при ошибке выполнения запроса к БД.</exception>
    public static int Add(this IAppDbContext context, UserBlackList entity) => context.Store(entity).Id;

    /// <summary>
    /// Получение черного списка пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя, владельца черного списка.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>Список заблокированных пользователей.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<List<UserBlackListItemDto>> GetByUser(this IAppDbContext context, int userId, CancellationToken cancellationToken) =>
        await context.Query<UserBlackList>()
        .Where(w => w.UserId == userId)
        .Include(e => e.Blacklisted).ThenInclude(e => e.Town)
        .Select(bl => new UserBlackListItemDto
        {
            Id = bl.Id,
            UserId = bl.UserId,
            BlacklistedId = bl.BlacklistedId,
            BlacklistedName = bl.Blacklisted.CompanyName,
            CityName = bl.Blacklisted.Town.Name,
            RegionName = bl.Blacklisted.Town.RegionName,
            Rating = bl.Blacklisted.Rating,
            SmallPhotoUrl = bl.Blacklisted.UserLogoUrl
        })
        .OrderBy(e => e.BlacklistedName)
        .ToListAsync(cancellationToken);

    public static async Task<List<UserBlackListItemDto>> GetByName(this IAppDbContext context, int userId, string name, CancellationToken cancellationToken) =>
        await context.Query<UserBlackList>()
        .Where(w => w.UserId == userId)
        .Include(e => e.Blacklisted).ThenInclude(e => e.Town)
        .Select(bl => new UserBlackListItemDto
        {
            Id = bl.Id,
            UserId = bl.UserId,
            BlacklistedId = bl.BlacklistedId,
            BlacklistedName = bl.Blacklisted.CompanyName,
            CityName = bl.Blacklisted.Town.Name,
            RegionName = bl.Blacklisted.Town.RegionName,
            Rating = bl.Blacklisted.Rating,
            SmallPhotoUrl = bl.Blacklisted.UserLogoUrl
        })
        .Where(w => EF.Functions.Like(w.BlacklistedName, $"%{name}%"))
        .OrderBy(e => e.BlacklistedName)
        .ToListAsync(cancellationToken);

    public static List<UserViewModel> GetBlackUsers(this IAppDbContext context, int userId)
    {

        var bl = context.Query<UserBlackList>()
            .Where(w => w.UserId == userId)
            .Select(w => w.BlacklistedId).ToList();

        var users = context.Query<Models.Entities.User>()
            .Where(w => bl.Contains(w.Id))
            .Include(e => e.Town)
            .OrderBy(e => e.CompanyName)
            .ProjectToType<UserViewModel>().ToList();

        return users;
    }

    /// <summary>
    /// Удаление записи из черного списка пользователей.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception">Исключение при ошибке выполнения запроса к БД.</exception>
    public static async Task Delete(this IAppDbContext context, int id, CancellationToken cancellationToken) => await context.Query<UserBlackList>()
        .Where(w => w.Id == id)
        .ExecuteDeleteAsync(cancellationToken);

    /// <summary>
    /// Удаление записи из чЁрного списка пользователей.
    /// </summary>
    /// <param name="userId">ID user который добавил другого в чЁрный список.</param>
    /// <param name="blacklistedId">ID user которого добавили в чЁрный список.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns>True, если удаление данных произведено успешно.</returns>
    /// <exception cref="Exception">Исключение при ошибке выполнения запроса к БД.</exception>
    public static async Task<bool> DeleteUserBlackList(this IAppDbContext context, int userId, int blacklistedId, CancellationToken cancellationToken) => await context.Query<UserBlackList>()
        .Where(w => w.UserId == userId && w.BlacklistedId == blacklistedId)
        .ExecuteDeleteAsync(cancellationToken) > 0;

    /// <summary>
    /// Удаление черного списка пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception">Исключение при ошибке выполнения запроса к БД.</exception>
    public static async Task DeleteByUser(this IAppDbContext context, int userId, CancellationToken cancellationToken) => await context.Query<UserBlackList>()
        .Where(w => w.UserId == userId)
        .ExecuteDeleteAsync(cancellationToken);

    /// <summary>
    /// Проверка, находится ли пользователь в черном списке другого пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя, владельца черного списка.</param>
    /// <param name="checkedId">Идентификатор пользователя, которого проверяем.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>True, если пользователь checkedId находится в черном списке пользователя userId.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<bool> IsBlacklisted(this IAppDbContext context, int userId, int checkedId, CancellationToken cancellationToken) => await context.Query<UserBlackList>()
        .AnyAsync(a => a.UserId == userId && a.BlacklistedId == checkedId, cancellationToken);
}