using ChatFreeCore.Models;

namespace ChatFreeCore.DAL.Extensions;

public static class DeletedMessagesExtensions
{
    public static DeletedMessage GetDeletedMessage(this IAppDbContext context, int id) => context.Query<DeletedMessage>()
        .FirstOrDefault(x => x.Id == id);

    public static List<DeletedMessage> GetDeletedMessages(this IAppDbContext context, int? userId = null, int? roomId = null)
    {
        var query = context.Query<DeletedMessage>();

        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId);

        if (roomId.HasValue)
            query = query.Where(x => x.RoomId == roomId);

        return query.ToList();
    }

    /// Добавить список сообщений в таблицу удаленных => Удаление ВСЕХ сообщений из чата по полученным ID
    public static bool ChatDelete(this IAppDbContext context, int userId, int roomId, List<int>? ids)
    {
        if (ids == null && !ids.Any())
            return false;

        using var transaction = context.Database.BeginTransaction();
        foreach (var id in ids)
            context.Store(new DeletedMessage { UserId = userId, RoomId = roomId, MessageId = id });

        transaction.Commit();

        return true;
    }

    /// <summary>
    /// Все сообщения удаленные текущим пользователем
    /// </summary>
    /// <param name="userId">currentUserId Текущего пользователя</param>
    /// <returns>List<DeletedMessage></returns>
    public static List<DeletedMessage> GetDeleteMessagesByUser(this IAppDbContext context, int userId) => context.Query<DeletedMessage>()
        .Where(x => x.UserId == userId)
        .ToList();

    /// <summary>
    /// Добавить одно сообщение в Таблицу Удаленных ==  Удаление выполнил currentUserId
    /// </summary>
    /// <param name="currentUserId">ID текущего пользователя </param>
    /// <param name="messageId">ID текущего сообщения </param>
    /// <param name="respondentId">ID текущего собеседника</param>
    /// <returns></returns>
    public static bool AddDeletedMessage(this IAppDbContext context, int userId, int messageId, int roomId) =>
        context.Store(new DeletedMessage { UserId = userId, RoomId = roomId, MessageId = messageId }).Id > 0;

    public static int AddDeletedMessage(this IAppDbContext context, DeletedMessage deletedMessage) => context.Store(deletedMessage).Id;

    /// <summary>
    /// получить данные о том что сообщение удалено по MessageId
    /// </summary>
    /// <param name="messageId">messageId</param>
    /// <returns>true OR false</returns>
    public static bool GetDeletedMessageByMessageId(this IAppDbContext context, int messageId) => context.Query<DeletedMessage>()
        .Any(x => x.MessageId == messageId);


    /// <summary>
    /// Все сообщения удаленные текущим пользователем в определенной Комнате  СООБЩЕНИЙ
    /// </summary>
    /// <param name="CurrentUserId">currentUserId Текущего пользователя</param>
    /// <param name="roomId">ИД Комнаты Сообщений roomId</param>
    /// <returns>List<DeletedMessage></returns>
    public static List<DeletedMessage> GetDeleteMessagesCurrentUserRoomId(this IAppDbContext context, int currentUserId, int roomId) => context.Query<DeletedMessage>()
        .Where(x => x.UserId == currentUserId && x.RoomId == roomId)
        .ToList();
}