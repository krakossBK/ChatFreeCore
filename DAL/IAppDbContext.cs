using ChatFreeCore.Models.Entities;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ChatFreeCore.DAL;

/// <summary>
/// interface - интерфейс для <br>
/// работы с СУБД </br>
/// </summary>
public interface IAppDbContext
{
    DatabaseFacade Database { get; }
    ChangeTracker ChangeTracker { get; }

    /// <summary>
    /// создать запись в СУБД
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="model">модель данных</param>
    /// <returns></returns>
    T Store<T>(T model) where T : class;

    /// <summary>
    /// обновить запись в СУБД
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="model">модель данных</param>
    /// <returns></returns>
    bool UpdateVm<T>(T model) where T : class;

    /// <summary>
    /// Получить данные из базы по запросу 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    IQueryable<T> Query<T>() where T : class;

    /// <summary>
    /// создать запись в СУБД Асинхронно
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="model">модель данных</param>
    /// <returns></returns>
    Task<T> StoreAsync<T>(T model) where T : class;

    /// <summary>
    /// обновить запись в СУБД Асинхронно
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="model">модель данных</param>
    /// <returns></returns>
    Task<bool> UpdateVmAsync<T>(T model) where T : class;
   
    DbSet<DeletedMessage> DeletedMessages { get; }

    DbSet<DialogInfo> DialogInfos { get; }

    DbSet<UserFile> Files { get; }

    DbSet<Log> Logs { get; }

    DbSet<Message> Messages { get; }

    DbSet<PushClient> PushClients { get; }
    DbSet<Room> Roums { get; }

    DbSet<User> Users { get; }

    DbSet<UserLoginEvent> UserLoginEvents { get; }
}