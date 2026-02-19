using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ChatFreeCore.Models._ViewModels;

namespace ChatFreeCore.DAL.Extensions;

public static class MessageQueryExtensions
{
    /// <summary>
    /// Получить данные сообщения по его messageId
    /// </summary>
    /// <param name="id">ID сообщения </param>
    /// <returns>message</returns>
    /// <exception cref="Exception"></exception>
    public static Message? GetMessage(this IAppDbContext context, int id) => context.Query<Message>()
        .FirstOrDefault(f => f.Id == id);

    public static List<Message> GetMessages(this IAppDbContext context, int senderId, int recipientId = 0) => [.. context
        .Query<Message>()
        .Where(w => recipientId == 0 || (w.SenderId == senderId && w.RecipientId == recipientId) || (w.SenderId == recipientId && w.RecipientId == senderId))
        .Where(w => recipientId != 0 || w.SenderId == senderId && w.RecipientId == recipientId)];

    /// <summary>
    /// Вычислить количество не прочтенных сообщений 
    /// </summary>
    /// <param name="recipientId">recipientId - Получатель </param>
    /// <returns></returns>
    public static int GetUnreadMessagesCount(this IAppDbContext context, int recipientId)
    {
       int mCount =  context.Query<Message>()
                            .Count(w => w.RecipientId == recipientId && !w.IsRead);

        return mCount;
    }

    public static int AddMessage(this IAppDbContext context, Message message) => context.Store(message).Id;
    
    public static int AddMessageAsync(this IAppDbContext context, Message message) => context.StoreAsync(message).Id;

    /// <summary>
    /// Все сообщения отмечены как прочитанные<br />
    /// </summary>
    /// <param name="recipientId"></param>
    /// <returns></returns>
    public static bool MarkMessagesAsReadALL(this IAppDbContext context, int recipientId) => context.Query<Message>()
        .Where(w => w.RecipientId == recipientId && !w.IsRead)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsRead, true)
            .SetProperty(p => p.MessageStatusId, MessageStatuses.readed)) > 0;

    

   

    /// <summary>
    /// Помечает сообщения прочитанными
    /// </summary>
    /// <param name="ids">Список Id сообщений</param>
    public static bool UpdateMessageSetIsReadTrue(this IAppDbContext context, List<int> ids) => context.Query<Message>()
        .Where(w => ids.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsRead, true)) > 0;

    public static bool DeleteMessage(this IAppDbContext context, int id) => context.Query<Message>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    public static int? GetLastMessageId(this IAppDbContext context, int userId) => context.Query<Message>()
        .OrderByDescending(o => o.Id)
        .FirstOrDefault(w => w.RecipientId == userId || w.SenderId == userId && w.Text != C.MessageTextEmpty)?.Id;

    /// <summary>
    /// Количество сообщений полученых текущим пользователем и не Прочтенных
    /// Для отображения на кнопке Открыть Новый Чат
    /// </summary>
    /// <param name="recipientId">ИД текущего пользователя </param>
    /// <returns></returns>
    public static List<Message> GetUnreadMessagesRecipientId(this IAppDbContext context, int recipientId) => [.. context.Query<Message>().Where(w => !w.IsRead && w.RecipientId == recipientId && w.Text != C.MessageTextEmpty)];

    /// <summary>
    /// Количество сообщений полученых текущим пользователем и не Прочтенных
    /// Без тех сообщений которые == ОЧИСТИТЬ ЧАТ
    /// Для отображения в списке ДИАЛОГОВ как миничата так и стр. Сообщения
    /// </summary>
    /// <param name="recipientId">ИД текущего пользователя </param>
    /// <returns>Count Message </returns>
    public static List<Message> GetUnreadRecipientMessages(this IAppDbContext context, int recipientId) => [.. context.Query<Message>().Where(w => w.RecipientId == recipientId && !w.IsRead && w.Text != C.MessageTextEmpty)];

    /// <summary>
    /// Получаем все сообщения отправленные текущим пользователем без удаленных им же Сообщений
    /// </summary>
    /// <param name="senderId">ID текущего поьзователя</param>
    /// <returns>List<Message>() == список сообщений</returns>
    public static List<Message> GetMessagesFromMeWithoutDeleted(this IAppDbContext context, int senderId) => [.. context.Query<Message>().Where(w => w.SenderId == senderId && !w.IsRead).OrderByDescending(w => w.Id)];

    /// <summary>
    /// Запись статуса сообщения о добавлении в Партнеры
    /// </summary>
    /// <param name="id">Id Сообщения</param>
    /// <param name="RegularClientStatus">Id Статуса или Разрешить(Confirmed) или Отказать(Denied) </param>
    /// <returns>true OR false</returns>
    public static bool MarkMessagesIsRequestRegularClientStatus(this IAppDbContext context, int id, int RegularClientStatus) => context.Query<Message>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsRequestRegularClientStatus, RegularClientStatus)
        ) > 0;

    /// <summary>
    /// Получить Id сообщения для дальнейшего обновления IsRequestRegularClientStatus при отмене запроса на добавление в партнеры по инициативе Юзера сделавшего запрос
    /// </summary>
    /// <param name="partnerId">Id Юзера возможного партнера</param>
    /// <param name="currentUserId">Id Юзера отправившего запрос</param>
    /// <param name="partnerStatus">PartnerStatus</param>
    /// <returns>Id сообщения</returns>
    public static int? GetMessageIdRequestFromPartners(this IAppDbContext context, int partnerId, int currentUserId, int partnerStatus) => context
        .Query<Message>()
        .FirstOrDefault(w => w.RecipientId == partnerId && w.RequestProfileUserId == currentUserId && w.IsRequestRegularClientStatus == partnerStatus)
        ?.Id;

    

    /// <summary>
    /// Все сообщения текущего пользователя без messageTextEmpty и без welcomeText
    /// </summary>
    /// <param name="currentUserId">currentUserId</param>
    /// <returns> List<Message></returns>
    public static List<Message> GetMessagesСurrentUser(this IAppDbContext context, int currentUserId) => [.. context.Query<Message>()
        .Where(w => w.Text != C.MessageTextEmpty && w.RecipientId == currentUserId)];

    /// <summary>
    /// Получаем все сообщения отправленные текущим пользователем 
    /// </summary>
    /// <param name="senderId">ID текущего поьзователя</param>
    /// <returns>List<MessageViewModel>() == список сообщений</returns>
    public static List<MessageViewModel> SendCurrentUserIdMessages(this IAppDbContext context, int currentUserId) => [.. context.Query<Message>()
        .Where(w => w.SenderId == currentUserId)
        .Select(s => s.Adapt<MessageViewModel>())];

    

    /// <summary>
    /// Все полученные сообщения текущего пользователя по определенному статусу 
    /// </summary>
    /// <param name="currentUserId">Текущий Пользователь</param>
    /// <param name="messageStatus">(int)MessageStatuses</param>
    /// <returns>List<Message> result == список сообщений</returns>
    public static List<Message> GetMessagesOfMessageStatus(this IAppDbContext context, int currentUserId, int messageStatus) => [.. context.Query<Message>()
        .Where(w => w.RecipientId == currentUserId && w.MessageStatusId ==(MessageStatuses)messageStatus)];

    /// <summary>
    /// обновить все полученные сообщения на Необходимый статус
    /// </summary>
    /// <param name="ids">Список Id сообщений</param>
    /// <param name="messageStatus">(int)MessageStatuses</param>
    /// <returns>true OR false</returns>
    public static bool UpdateMessageStatus(this IAppDbContext context, List<int> ids, int messageStatus) => context.Query<Message>()
        .Where(w => ids.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.MessageStatusId, (MessageStatuses)messageStatus)
        ) > 0;

    ///// <summary>
    ///// Если показатель непрочитанных сбрасывается сразу после первого перехода.
    ///// Тогда цвет должен меняться после второго перехода в диалог
    ///// </summary>
    ///// <param name="recipientId">Получатель - currentUser.Id</param>
    ///// <param name="roomId">ID комнаты Сообщений - roomId</param>
    ///// <param name="firstRead">firstRead = 1</param>
    ///// <returns>true OR false</returns>
    //public static bool GetFirstReaded(this IAppDbContext context, int recipientId, int roomId, int firstRead) => context.Query<Message>()
    //    .Where(w => w.RoomId == roomId && w.RecipientId == recipientId)
    //    .ExecuteUpdate(e => e
    //        .SetProperty(p => p.FirstRead, firstRead == 1)
    //    ) > 0;


   

    ///// <summary>
    ///// Все сообщения текущего пользователя c выбранным пользователем по RoomId
    ///// в момент загрузки ОКНА Сообщений 
    ///// надо учесть что здесь же должны быть и не прочитанные сообщения
    ///// и не должно быть сообщений => "+ C.messageTextEmpty +"
    ///// </summary>
    ///// <param name="roomId">Id Комнаты Сообщений</param>
    ///// <returns>List<Message> result == список сообщений</returns>
    //public static List<Message> GetMessagesRoom(this IAppDbContext context, int roomId) => [.. context.Query<Message>().Where(w => w.RoomId == roomId && w.Text != C.MessageTextEmpty)];

    ///// <summary>
    ///// Все сообщения отмечены как прочитанные <br />
    ///// условия отбора roomId <br />
    ///// recipientId == currentUser.Id - тот кто переходит в Комнату Сообщений
    ///// </summary>
    ///// <param name="roomId">ИД Комнаты Сообщений</param>
    ///// <param name="recipientId">ИД Отправителя</param>
    ///// <returns>true OR false</returns>
    //public static bool MarkMessagesAsReadToRoomIdAndRecipientId(this IAppDbContext context, int roomId, int recipientId, int messageStatusId) => context.Query<Message>()
    //    .Where(w => !w.IsRead && w.RoomId == roomId && w.RecipientId == recipientId)
    //    .ExecuteUpdate(e => e
    //        .SetProperty(p => p.IsRead, true)
    //        .SetProperty(p => p.FirstRead, true)
    //        .SetProperty(p => p.MessageStatusId, messageStatusId)
    //    ) > 0;


    /// <summary>
    ///  Все не прочитанные сообщения текущего пользователя 
    /// </summary>
    /// <param name="userId">Получатель Сообщений - текущий Юзер</param>
    /// <returns>Число не прочитанных Сообщений</returns>
    /// <exception cref="Exception"></exception>
    public static int GetUnReadMessage(this IAppDbContext context, int userId) => context.Query<Message>()
        .Count(w => !w.IsRead && w.RecipientId == userId);

    ///// <summary>
    ///// Все сообщения по ИД Комнаты Сообщений roomId
    ///// </summary>
    ///// <param name="roomId">RoomId = @RoomId</param>
    ///// <returns>List<Message> </returns>
    ///// <exception cref="Exception"></exception>
    //public static List<Message> GetAllMessagesRoom(this IAppDbContext context, int roomId) => [.. context.Query<Message>().Where(w => w.RoomId == roomId)];

    /// <summary>
    /// Обновить статус Сообщений у отправителя при входе получателя на сайт на стр. ROOMS.cshtml
    /// </summary>
    /// <param name="recipientId">Id получателя</param>
    /// <param name="messageStatusId">Id статус Сообщений</param>
    /// <param name="senderId">Id отправителя</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdateStatusMessage(this IAppDbContext context, int recipientId, int messageStatusId, int senderId) => context.Query<Message>()
        .Where(w => w.RecipientId == recipientId && w.SenderId == senderId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.MessageStatusId, (MessageStatuses)messageStatusId)
        ) > 0;

    /// <summary>
    /// Изменить статус сообщения на прочитано
    /// </summary>
    /// <param name="messageId">messageId сообщения</param>
    /// <returns>true OR false</returns>
    public static bool MarkMessageIdAsRead(this IAppDbContext context, int messageId) => context.Query<Message>()
        .Where(w => w.Id == messageId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsRead, true)
            .SetProperty(p => p.MessageStatusId,MessageStatuses.readed)
        ) > 0;


    /// <summary>
    /// Изменить статус сообщения на Доставлено
    /// </summary>
    /// <param name="messageId">messageId сообщения</param>
    /// <returns>true OR false</returns>
    public static bool UpdateStatusMessageAsDelivered(this IAppDbContext context, int messageId) => context.Query<Message>()
        .Where(w => w.Id == messageId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.MessageStatusId, MessageStatuses.delivered)
        ) > 0;

    /// <summary>
    /// Обновить статус всех Сообщений получателя при входе на сайт <br /> 
    /// во всех Комнатах Сообщений с sent на delivered
    /// </summary>
    /// <param name="recipientId">Id получателя</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool UpdateStatusMessageRecipientId(this IAppDbContext context, int recipientId) => context.Query<Message>()
        .Where(w => w.RecipientId == recipientId && w.MessageStatusId == (int)MessageStatuses.sent)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.MessageStatusId, MessageStatuses.delivered)
        ) > 0;


    ///// <summary>
    ///// обновить все полученные сообщения на Необходимый статус при входе получателя в Комнату Сообщений
    ///// </summary>
    ///// <param name="roomId">ID комнаты сообщений</param>
    ///// <param name="newMessageStatusId"> новый (int)MessageStatuses</param>
    ///// <param name="oldMessageStatusId"> старый (int)MessageStatuses</param>
    ///// <returns>true OR false</returns>
    //public static bool UpdateStatusMessagesInRoom(this IAppDbContext context, int roomId, int newMessageStatusId, int oldMessageStatusId) => context.Query<Message>()
    //    .Where(w => w.RoomId == roomId && w.MessageStatusId == (MessageStatuses)oldMessageStatusId)
    //    .ExecuteUpdate(e => e
    //        .SetProperty(p => p.MessageStatusId, newMessageStatusId)
    //    ) > 0;

    /*********************************************************************************************************/
    /*            Восстановление учетной записи пользователя                  */
    /// <summary>
    /// Все сообщения полученные текущим пользователем без messageTextEmptyи Все сообщения отправленные текущим пользователем
    /// </summary>
    /// <param name="currentUserId">RecipientId = @СurrentUserId OR SenderId=@СurrentUserId</param>
    /// <param name="messageTextEmpty">C.MessageTextEmpty ->> Id "пользователя" Системные оповещения</param>
    /// <returns> List<Message></returns>
    public static async Task<List<Message>> GetAllMessagesСurrentUser(this IAppDbContext context, int currentUserId, CancellationToken cancellationToken) => await context.Query<Message>()
        .Where(w => w.Text != C.MessageTextEmpty && (w.RecipientId == currentUserId || w.SenderId == currentUserId))
        .ToListAsync(cancellationToken);

    /// <summary>
    /// Изменить статус запроса на Партнерство
    /// </summary>
    /// <param name="messageId">messageId сообщения</param>
    /// <returns>true OR false</returns>
    public static bool UpdateMessagePartnerStatusDenied(this IAppDbContext context, int messageId) => context.Query<Message>()
        .Where(w => w.Id == messageId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsRequestRegularClientStatus, (int)CompanionStatuses.Denied)
        ) > 0;
}