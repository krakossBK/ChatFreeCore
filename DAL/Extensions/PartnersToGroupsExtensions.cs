using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class PartnersToGroupsExtensions
{
    /// <summary>
    /// Добавления Id Регулярного клиента в Группу
    /// </summary>
    /// <param name="RegularClientsToGroups">RegularClientsToGroups regularClientsToGroups</param>
    /// <returns>Id добавленной записи</returns>
    /// <exception cref="Exception"></exception>
    public static int AddGroup(this IAppDbContext context, PartnersToGroups partnersToGroups) => context.Store(partnersToGroups).Id;

    /// <summary>
    /// Обновление данных об уже назначенной группе Id Регулярного клиента
    /// </summary>
    /// <param name="RegularClientsToGroups">RegularClientsToGroups regularClientsToGroups</param>
    /// <returns>Id добавленной записи</returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdateGroupUser(this IAppDbContext context, PartnersToGroups partnersToGroups, int groupId) => context.Query<PartnersToGroups>()
        .Where(w => w.GroupId == groupId && w.UserId == partnersToGroups.UserId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.GroupId, partnersToGroups.GroupId)) > 0;

    /// <summary>
    /// Получение данных об IdS Пользователях в выбранных группах текущего пользователя
    /// </summary>
    /// <param name="GroupId">Id Группы</param>
    /// <returns>List<IdS UserId></returns>
    /// <exception cref="Exception"></exception>
    public static List<int> GetUsersToGroups(this IAppDbContext context, List<int> groupIdS) => [.. context.Query<PartnersToGroups>()
        .Where(w => groupIdS.Contains(w.GroupId))
        .Select(s => s.UserId)];

    /// <summary>
    /// Получение данных о всех группах партнера
    /// </summary>
    /// <param name="respondentId">Id партнера</param>
    /// <returns>List<IdS GroupId></returns>
    /// <exception cref="Exception"></exception>
    public static List<int> GetGroupsToUser(this IAppDbContext context, int respondentId) => [.. context.Query<PartnersToGroups>()
        .Where(w => w.UserId == respondentId)
        .Select(s => s.GroupId)];

    /// <summary>
    /// Удаление UserId из GroupId (Группы)
    /// </summary>
    /// <param name="RegularClientsToGroups">regularClientsToGroups</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteGroup(this IAppDbContext context, int groupId, int userId) => context.Query<PartnersToGroups>()
        .Where(w => w.GroupId == groupId && w.UserId == userId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удаление UserId из GroupId (Группы)
    /// </summary>
    /// <param name="RegularClientsToGroups">regularClientsToGroups</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteGroup(this IAppDbContext context, PartnersToGroups partnersToGroups) => context.Query<PartnersToGroups>()
        .Where(w => w.GroupId == partnersToGroups.GroupId && w.UserId == partnersToGroups.UserId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удаление Всех UserId из GroupId (Группы) при удалении группы 
    /// </summary>
    /// <param name="groupId">groupId</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteAllUserToGroup(this IAppDbContext context, int groupId) => context.Query<PartnersToGroups>()
        .Where(w => w.GroupId == groupId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Проверка  Добавленного в группуна уникальность 
    /// </summary>
    /// <param name="GroupId">id группы </param>
    /// <param name="UserId">id Юзера</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool GetUserToGroupUnique(this IAppDbContext context, int groupId, int userId) => context.Query<PartnersToGroups>()
        .Any(w => w.GroupId == groupId && w.UserId == userId);

    /// <summary>
    /// Проверка  Добавленного в группуна уникальность 
    /// </summary>
    /// <param name="GroupId">id группы </param>
    /// <param name="UserId">id Юзера</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool GetUserToGroupUnique(this IAppDbContext context, PartnersToGroups partnersToGroups) => context.Query<PartnersToGroups>()
        .Any(w => w.GroupId == partnersToGroups.GroupId && w.UserId == partnersToGroups.UserId);
}