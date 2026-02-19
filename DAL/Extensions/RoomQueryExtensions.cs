using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class RoomQueryExtensions
{
    // wtf???
    public static Room? GetRoom(this IAppDbContext context, Room room) => context.Query<Room>()
        .FirstOrDefault(w => w.RoomName == room.RoomName);

    public static List<Room> GetRooms(this IAppDbContext context, int senderId) => context.Query<Room>()
        .Where(w => w.SenderId == senderId).ToList();

    /// <summary>
    /// получить данные Комнаты Сообщений по Названию Комнаты 
    /// </summary>
    /// <param name="roomName">string roomName = Название Комнаты </param>
    /// <returns>Room</returns>
    /// <exception cref="Exception"></exception>
    public static Room? GetRoomInRoomName(this IAppDbContext context, string roomName) => context.Query<Room>()
        .FirstOrDefault(w => w.RoomName == roomName);

    // Добавить данные в тaблицу Rooms

    public static int AddRoom(this IAppDbContext context, Room room) => context.Store(room).Id;

    public static bool RestondentFromRoom(this IAppDbContext context, Room room) => context.Query<Room>()
        .Any(e => e.RoomName == room.RoomName && e.SenderId == room.SenderId);

    public static bool DeleteRoomRespondent(this IAppDbContext context, Room room) => context.Query<Room>()
        .Where(e => e.RoomName == room.RoomName && e.SenderId == room.SenderId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// удалить все комнаты сообщений Юзера при выходе с сайта
    /// </summary>
    /// <param name="SenderId">senderId</param>
    /// <exception cref="Exception"></exception>
    public static void DeleteUserRooms(this IAppDbContext context, int senderId) => context.Query<Room>()
        .Where(w => w.SenderId == senderId)
        .ExecuteDelete();

    public static bool DeleteRoomFromSenderId(this IAppDbContext context, int senderId) => context.Query<Room>()
        .Where(w => w.SenderId == senderId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// проверить, подключен ли RecipientId в комнате RoomName
    /// </summary>
    /// <param name="roomName">roomName</param>
    /// <param name="recipientId">recipientId</param>
    /// <param name="isActive">isActive</param>
    /// <returns>true OR false</returns>
    public static bool CheckIsActive(this IAppDbContext context, string roomName, int recipientId, bool isActive) => context.Query<Room>()
        .Where(w => w.RoomName == roomName && w.RecipientId == recipientId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsActive, isActive)) > 0;

    /// <summary>
    /// проверить, существует ли комната при присоединении к Комнате Сообщений
    /// </summary>
    /// <param name="roomName">roomName</param>
    /// <returns>true OR false</returns>
    public static bool CheckIfRoomExists(this IAppDbContext context, string roomName) => context.Query<Room>()
        .Any(a => a.RoomName == roomName);

    /// <summary>
    /// Получить данные комнаты
    /// </summary>
    /// <param name="id">RoomId</param>
    /// <returns>Room</returns>
    /// <exception cref="Exception"></exception>
    public static Room? GetRoomForRoomId(this IAppDbContext context, int roomId) => context.Query<Room>()
        .FirstOrDefault(w => w.Id == roomId);

    /// <summary>
    /// получить ID комнаты по имени комнаты
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static int GetRoomID(this IAppDbContext context, string roomName) => context.Query<Room>()
        .First(w => w.RoomName == roomName)
        .Id;

    public static int Add_Room(this IAppDbContext context, Room room) => context.Store(room).Id;

    /// <summary>
    /// проверить, существует ли RecipientId в комнате RoomName
    /// </summary>
    /// <param name="roomName">roomName</param>
    /// <param name="recipientid">recipientid</param>
    /// <returns>true OR false</returns>
    public static bool CheckIfRecipientIdToRoomExists(this IAppDbContext context, string roomName, int recipientId) => context.Query<Room>()
        .Any(a => a.RoomName == roomName && a.RecipientId == recipientId);

    /// <summary>
    /// проверить, Состояние RecipientId в комнате RoomName - активен или нет
    /// </summary>
    /// <param name="roomName">roomName</param>
    /// <param name="recipientId">recipientId</param>
    /// <returns>true OR false</returns>
    public static bool IsActiveUserToRoom(this IAppDbContext context, string roomName, int recipientId) => context.Query<Room>()
        .Any(a => a.Id == recipientId && a.RoomName == roomName && a.IsActive);

    /// <summary>
    /// проверить, подключен ли RecipientId в комнате RoomName
    /// </summary>
    /// <param name="roomName">roomName</param>
    /// <param name="recipientId">recipientId</param>
    /// <param name="isActive">isActive</param>
    /// <returns>true OR false</returns>
    public static bool Check_IsActive(this IAppDbContext context, string roomName, int recipientId, bool isActive) => context.Query<Room>()
        .Where(w => w.RoomName == roomName && w.RecipientId == recipientId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsActive, isActive)) > 0;

    /// <summary>
    ///  Удалить recipientId из комнаты диалога
    /// </summary>
    /// <param name="roomName"></param>
    /// <param name="recipientId"></param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteUserFromRoom(this IAppDbContext context, string roomName, int recipientId) => context.Query<Room>()
        .Where(w => w.RoomName == roomName && w.RecipientId == recipientId)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удалить комнату сообщений по решению SenderId
    /// </summary>
    /// <param name="roomName">комнатa сообщений</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteRoomAtUser(this IAppDbContext context, string roomName) => context.Query<Room>()
        .Where(w => w.RoomName == roomName)
        .ExecuteDelete() > 0;
}