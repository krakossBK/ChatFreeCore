using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ChatFreeCore.DAL.Extensions;

public static class GroupsExtensions
{
    /// <summary>
    /// Добавления данных в Группу по Постоянным Клиентам
    /// </summary>
    /// <param name="group">Group group</param>
    /// <returns>Id добавленной записи</returns>
    /// <exception cref="Exception"></exception>
    public static int AddGroup(this IAppDbContext context, Groups group) => context.Store(group).Id;

    /// <summary>
    /// Получение данных о Группах Пользователя с Постоянными клиентами
    /// </summary>
    /// <param name="userId">Id Пользователя</param>
    /// <returns>List<Group></returns>
    /// <exception cref="Exception"></exception>
    public static List<Groups> GetGroups(this IAppDbContext context, int userId) => [.. context.Query<Groups>()
        .Include(e => e.Partners)
        .Where(w => w.UserId == userId)
        .OrderBy(o => o.Name)];


    /// <summary>
    /// Получение данных о Группах Пользователя с Постоянными клиентами
    /// </summary>
    /// <param name="userId">Id Пользователя</param>
    /// <returns>List<GroupsViewModel></returns>
    /// <exception cref="Exception"></exception>
    public static List<GroupsViewModel> GetGroupsViewModel(this IAppDbContext context, int userId)
    {
        List<GroupsViewModel> groupsViewModel = [.. context.Query<Groups>()
        .Include(e => e.Partners)
        .Where(w => w.UserId == userId)
        .OrderBy(o => o.Name)
        .ProjectToType<GroupsViewModel>()];

        return groupsViewModel;
    }

    /// <summary>
    /// Получение данных о Группe
    /// </summary>
    /// <param name="groupId">Id Group</param>
    /// <returns> Group </returns>
    /// <exception cref="Exception"></exception>
    public static Groups? GetGroup(this IAppDbContext context, int groupId) => context.Query<Groups>()
        .FirstOrDefault(f => f.Id == groupId);

    /// <summary>
    /// Обновление данных о названии Группы
    /// </summary>
    /// <param name="group"></param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdateGroupName(this IAppDbContext context, Groups group) => context.Query<Groups>()
        .Where(w => w.Id == group.Id)
        .ExecuteUpdate(e => e.SetProperty(p => p.Name, group.Name)) > 0;

    /// <summary>
    /// Удаление Группы
    /// </summary>
    /// <param name="id">Group Id</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteGroup(this IAppDbContext context, int id) => context.Query<Groups>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    public static int CheckGroup(this IAppDbContext context, int userId, string name, int id = 0) => context.Query<Groups>()
        .Count(w => w.Name == name && w.UserId == userId);

}