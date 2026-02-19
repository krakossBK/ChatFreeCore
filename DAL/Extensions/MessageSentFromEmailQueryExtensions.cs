using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class MessageSentFromEmailQueryExtensions
{
    public static int AddMessage(this IAppDbContext context, MessageSentFromEmail messageSentFromEmail) => context
        .Store(messageSentFromEmail).Id;

    /// <summary>
    ///  пoлучить список непрочитанных сообщений для дальнейшего его удаления по каждому конкретному диалогу при его Открытии 
    /// </summary>
    /// <param name="recipientId">recipientId - получатель</param>
    /// <param name="senderId">senderId - отправитель</param>
    /// <param name="adIdM">id Объявления</param>
    /// <returns>List<int> IdS</returns>
    /// <exception cref="Exception"></exception>
    public static List<int> GetIdSMessages(this IAppDbContext context, int recipientId, int senderId, int adIdM) => context.Query<MessageSentFromEmail>()
        .Where(w => w.RecipientId == recipientId && w.SenderId == senderId && w.AdIdM == adIdM)
        .Select(s => s.Id)
        .ToList();

    /// <summary>
    /// Удалить уже прочитанные сообщения или уже отправленные 
    /// </summary>
    /// <param name="ids">Список Id сообщений</param>
    /// <returns>true OR false</returns>
    public static bool DeleteMessages(this IAppDbContext context, List<int> ids) => context.Query<MessageSentFromEmail>()
        .Where(w => ids.Contains(w.Id))
        .ExecuteDelete() > 0;

    /// <summary>
    /// пoлучить список User Id (непрочитанных сообщений) для подготовки письма Группировка по RecipientId получатель id  
    /// </summary>
    /// <returns>List<int> RecipientIdS</returns>
    /// <exception cref="Exception"></exception>
    public static List<int> GetRecipientIdSMessages(this IAppDbContext context) => context.Query<MessageSentFromEmail>()
        .Select(s => s.RecipientId).ToList();

    /// <summary>
    /// Удалить все сообщения по окончании 30 минут работы аглоритма из  FunctionEmailSendThirtyMinutes(); Global.ASAX 
    /// </summary>
    /// <returns>true OR false</returns>
    public static bool DeleteAllMessages(this IAppDbContext context) => context.Query<MessageSentFromEmail>()
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удалить все сообщения Одного Пользователя отобранные для алгоритма отправка через 30 минут работ 
    /// </summary>
    /// <param name="recipientId">Id Usera получатель Сообщений</param>
    /// <returns>true OR false</returns>
    public static bool DeleteAllMessagesRecipientId(this IAppDbContext context, int recipientId) => context.Query<MessageSentFromEmail>()
        .Where(w => w.RecipientId == recipientId)
        .ExecuteDelete() > 0;
}