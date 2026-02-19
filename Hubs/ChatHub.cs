using ChatFreeCore.AppCode;
using ChatFreeCore.DAL;
using ChatFreeCore.DAL.Extensions;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;

namespace ChatFreeCore.Hubs;

[Authorize]
// [HubName("chatHub")]
public class ChatHub(ILogger<ChatHub> logger, IAppDbContext appContext) : Hub<IChatHub>
{
    private readonly IAppDbContext _appContext = appContext;
    private readonly ILogger<ChatHub> _logger = logger;

    #region Переменные

    /// <summary>
    /// Id User - ID пользователя (пример: 14) <br />
    /// Context.ConnectionId - имя (пример: 03e42e5b-4946-4a7f-9a1c-2e29f9f48ade)
    /// </summary>
    private static readonly ConcurrentDictionary<string, string> UsersToChatHub = new();

    /// <summary>
    /// Id User - ID пользователя (пример: 14) <br />
    /// roomId - ИД группы (пример: 12)
    /// </summary>
    private static readonly ConcurrentDictionary<string, string> UsersRoom = new();

    /// <summary>
    /// Id User - ID пользователя (пример:14) <br />
    /// получаем из  $.connection.hub.qs = { 'hub': sessionStorage.getItem('hub') };
    /// </summary>
    private string idUser;

    //public IAppDbContext AppContext => _appContext;

    #endregion

    #region Получение UserId ->> Convert.ToString(Context.UserIdentifier)

    public string NameUserId()
    {
        string userId = Convert.ToString(Context.UserIdentifier);
        _logger.LogInformation("ChatHub  public string NameUserId() ->> {userId}", userId);
        return userId;
    }

    #endregion

    #region Отправить сообщения пользователю
    /// <summary>
    /// отправка сообщения пользователю <br />
    /// hubConnection.invoke("SendChatMessage", jsonMessage); // отправка данных серверу <br />
    /// ✅ js clients.sendUpdateRooms(jsonMessage)
    ///  ->> всем, кроме меня;
    /// </summary>
    /// <param name="jsonMessage">jsonMessage</param>
    /// <returns></returns>
    public async Task SendChatMessage(string jsonMessage)
    {
        Message message = JsonSerializer.Deserialize<Message>(jsonMessage);

        // _logger.LogInformation("public async Task SendChatMessage(string jsonMessage) {message.RoomId}", message.RoomId);

        await Clients.Others.GetMessage(jsonMessage);
    }
    #endregion

    #region Отправить сообщение в Системный Чат Получателя

    /// <summary>
    /// отправка сообщение в Системный Чат Получателя <br />
    /// ✅ js chat.server.sendSystemMessageAndUpdateRooms(jsonMessage); <br />
    /// ✅ js clients.sendSystemMessageAndUpdateRooms(jsonMessage)
    /// </summary>
    /// <param name="jsonMessage">jsonMessage</param>
    /// <returns></returns>
    public async Task SendToChatHubSystemMessage(string jsonMessage)
    {
        Message message = JsonSerializer.Deserialize<Message>(jsonMessage);
        if (!string.IsNullOrEmpty(message.Text))
            await Clients.Others.SendSystemMessageAndUpdateRooms(jsonMessage); // ->> всем, кроме меня
    }

    #endregion

    #region Отправить Cообщения пользователю по Объявлению Предложению или Запросу на Контракт

    /// <summary>
    /// Отправить Cообщения пользователю по Объявлению Предложению или Запросу на Контракт <br />
    ///  ✅ js clients.sendMessageAndUpdateRooms(jsonMessage)
    /// </summary>
    /// <param name="jsonMessage">jsonMessage</param>
    /// <returns></returns>
    public async Task SendToChatHubMessage(string jsonMessage)
    {
        Message message = JsonSerializer.Deserialize<Message>(jsonMessage);
        KeyValuePair<string, string> usersToChatHub =
            UsersToChatHub.FirstOrDefault(x => x.Key == Convert.ToString(message.RecipientId));
        string contextConnectionId = usersToChatHub.Value;
        if (!string.IsNullOrEmpty(message.TextHtml))
            await Clients.Others.SendMessageAndUpdateRooms(jsonMessage); //  разослать всем, кроме меня
    }

    #endregion



    #region override Task OnConnected()

    public override Task OnConnectedAsync()
    {
        //это от  C# Core ->>  Context.ConnectionIdleTimeout = TimeSpan.FromMinutes(30);

        string contextConnectionId = Context.ConnectionId;
        idUser = NameUserId();

        if (Convert.ToInt32(idUser) > 0)
            // ✅ обновить дату и время когда UserId создал соединение
            _appContext.UpdateUserLastOnline(Convert.ToInt32(idUser), C.MoscowDateTime);

        if (!string.IsNullOrEmpty(idUser) && !UsersToChatHub.ContainsKey(idUser))
            UsersToChatHub.TryAdd(idUser, Context.ConnectionId);

        return base.OnConnectedAsync();
    }

    #endregion

    #region вход Юзера в комнату сообщений  (на страницу чата) по ID комнаты (roomId)

    /// <summary>
    /// chat.server.joinRoom(name,  roomId);
    /// вход Юзера в комнату сообщений  (на страницу чата) по ID комнаты (roomId)
    /// </summary>
    /// <param name="name"> ID User</param>
    /// <param name="roomId">roomId </param>
    /// <returns></returns>
    public async Task JoinRoom(string name, string roomId)
    {
        UsersRoom.TryAdd(name, roomId); // включили name в Dictionary<string, string> UsersRoom - подключили к комнате ОДИН на один 
        await Clients.Others.UserJoinRoom(name, roomId); // ✅ js -> chat.clients.userJoinRoom(name, roomId);
    }

    #endregion

    #region выход Юзера из комнаты сообщений  по ID комнаты (roomId)

    /// <summary>
    /// chat.client.leaveRoom(name,  roomId); <br />  
    /// вход Юзера в комнату сообщений  (на страницу чата) по ID комнаты (roomId)
    /// </summary>
    /// <param name="name"> ID User</param>
    /// <param name="roomId">roomId </param>
    /// <returns></returns>
    public async Task LeaveRoom(string name, string roomId)
    {
        if (!UsersRoom.IsEmpty && UsersRoom.ContainsKey(name))
        {
            UsersRoom.TryRemove(name,
                out _); // выход Юзера из комнаты сообщений по номеру комнаты (roomId) ОДИН на один 
            await Clients.Others.LeaveRoom(name,
                roomId); // всем, кроме меня ✅   js chat.client.leaveRoom(name,  roomId);
        }
    }

    #endregion

    #region override Task OnDisconnected(bool stopCalled)

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var stopCalled = false;
        // ✅ js chat.client.disconnected(true);
        /// <summary>
        /// Метод OnDisconnected() обрабатывает удаление пользователей, если кто-то покидает чат. <br />
        /// Этот метод является асинхронным и будет вызываться всякий раз,  <br />
        /// когда соединение с клиентом закрывается (например, при закрытии браузера)
        /* OnDisconnected происходит в двух моментах
         1. когда покидаю страницу Диалогов
         2. когда покадаю страницу ЧАТА с конкретным пользователем
        так вот определяем эти пункт по Context.Headers["Referer"]
        если есть - то страница Диалогов
        если нет - то страница ЧАТОВ */
        string contextConnectionId = Context.ConnectionId;
        KeyValuePair<string, string> usersToChatHub =
            UsersToChatHub.FirstOrDefault(x => x.Value == contextConnectionId);
        int idUser = Convert.ToInt32(usersToChatHub.Key);
        _appContext.UpdateUserLastOnline(idUser, C.MoscowDateTime); // ✅ обновить дату и время когда currentUserId разорвал соединение 

        // ✅ Clients.Others -> уведомить всех, кроме меня  о том что idUser - разорвал соединение 
        Clients.Others
            .DisconnectedUserFromChatHub(
                idUser); // ✅ js  chat.client.disconnectedUsersFromChatHub = function (name) 
        if (stopCalled)
        {
            if (UsersToChatHub.Values.Count > 0)
            {
                if (!UsersRoom.IsEmpty)
                {
                    #region работа с roomId

                    // удалить данные о нахождении в Комнате Сообщений данного пользователя который покинул чат
                    // используя для этого только данные полученные из UsersRoom при помощи idUser
                    // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) UsersRoom -> {string.Join(", ", UsersRoom)}");

                    // 1. Определить ИД Комнаты Сообщений в которой он состоит
                    KeyValuePair<string, string> usersRoom =
                        UsersRoom.FirstOrDefault(x => x.Key == Convert.ToString(idUser));
                    string roomId = usersRoom.Value;
                    if (!string.IsNullOrEmpty(roomId))
                    {
                        // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) -> userId: ({idUser}), roomId: ({roomId}), {contextConnectionId}");
                        // и если ИД Комнаты Сообщений не пустое значение то выполнить ... п.2 и п.3

                        ////// 2. перевести статус активности в ROOM в FALSE
                        ////bool isActive = _appContext.CheckIsActive(roomId, idUser, false);
                        // 3. выполнить удаление  RemoveGroup(roomName, idUser.ToString());
                        UsersRoom.TryRemove(Convert.ToString(idUser), out _);
                        // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) -> userId: ({idUser}), roomId: ({roomId}), client {contextConnectionId} явно закрыл соединение");
                    }

                    #endregion
                }

                // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) UsersToChatHub -> {string.Join(", ", UsersToChatHub)}");
                // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) -> userId: ({idUser}), {contextConnectionId}");
                UsersToChatHub.TryRemove(Convert.ToString(idUser), out _);
                Clients.All.Disconnected(idUser); // ✅ js  chat.client.disconnected = function (name)
            }

            Trace.TraceInformation(string.Format(
                "Client {0} explicitly closed the connection (явно закрыл соединение)", contextConnectionId));
        }
        else
        {
            UsersToChatHub.TryRemove(Convert.ToString(idUser), out _);
            // logger.LogInformation($"public override Task OnDisconnected({stopCalled}) -> {contextConnectionId} timed out (время вышло)");
        }

        return base.OnDisconnectedAsync(exception); // ✅ js chat.client.disconnected(true);
    }

    #endregion

    #region Calls the notify method of the server Вызывает метод уведомления сервера

    /// <summary>
    /// chat.client.updateUsersToChatHub(currentUserId);
    /// </summary>
    /// <param name="name"></param>
    public async Task UpdateUsersToChatHub(string name)
    {
        await Clients.Others.UpdateUsersToChatHub(name); // chat.client.updateUsersToChatHub(currentUserId);
    }

    #endregion

    #region проверить при подключении к разговору == находиться ли Respondent В СЕТИ, или на странице Диалогов, или НЕ В СЕТИ

    /// <summary>
    /// проверить при подключении к разговору == находиться ли Respondent В СЕТИ, или на странице Диалогов, или НЕ В СЕТИ <br />
    ///  ✅ js chat.server.statusRespondent(respondentIdChat, roomId)
    /// </summary>
    /// <param name="respondent"> Id собеседника</param>
    /// <param name="roomId"> ID комнаты - чата </param>
    /// <returns>в сети или на странице Диалогов или НЕТ в сети</returns>
    public string StatusRespondent(string respondentId, string roomId)
    {
        MessageStatuses result = MessageStatuses.sent; // default ->> ✅ sent (ОТПРАВЛЕНО)
        if (UsersToChatHub.ContainsKey(respondentId))
        {
            result = MessageStatuses.delivered; // If respondentId set in UsersToChatHub ->> ✅ delivered (ДОСТАВЛЕНО) 
            KeyValuePair<string, string> userRoom = UsersRoom.FirstOrDefault(x => x.Key == respondentId);
            if (!string.IsNullOrEmpty(roomId) && userRoom.Value == roomId)
                result = MessageStatuses.readed; // if roomName set in UsersRoom ->> ✅ readed (ПРОЧИТАНО)
        }

        return Convert.ToString(result);
    }

    #endregion

    #region проверить находиться ли Отправитель В СЕТИ, или на странице Диалогов, или НЕ В СЕТИ

    /// <summary>
    ///  ✅ js chat.server.statusUser(string name)
    /// </summary>
    /// <param name="name">ID Юзера</param>
    /// <returns> результат</returns>
    public string StatusUser(string name)
    {
        string result = Convert.ToString(MessageStatuses.sent); // default ->> ✅ sent (ОТПРАВЛЕНО)
        KeyValuePair<string, string> userRoom = UsersRoom.FirstOrDefault(x => x.Key == name);
        if (!string.IsNullOrEmpty(userRoom.Value))
            result = Convert.ToString(MessageStatuses
                .readed); // if roomName set in UsersRoom ->> ✅ readed (ПРОЧИТАНО)
        else
        {
            if (UsersToChatHub.ContainsKey(name))
                result = Convert.ToString(MessageStatuses
                    .delivered); // if respondent set in UsersToChatHub ->> ✅ delivered (ДОСТАВЛЕНО)
        }

        return result;
    }

    #endregion

    #region Уход с сайта js chat.server.statusUserBeforeUnload

    /// <summary>
    /// ✅ js chat.server.statusUserBeforeUnload()
    /// </summary>
    /// <returns> результат</returns>
    public string StatusUserBeforeUnload()
    {
        string result = Convert.ToString(MessageStatuses.sent); // default ->> ✅ sent (ОТПРАВЛЕНО)

        KeyValuePair<string, string> usersToChatHub =
            UsersToChatHub.FirstOrDefault(x => x.Value == Context.ConnectionId);
        string idUser = usersToChatHub.Key;
        _appContext.UpdateUserLastOnline(Convert.ToInt32(idUser),
            C.MoscowDateTime); // ✅ обновить дату и время когда Context.ConnectionId разорвал соединение 

        if (!string.IsNullOrEmpty(idUser)
            && !UsersRoom.IsEmpty
            && UsersRoom.ContainsKey(idUser))
            UsersRoom.TryRemove(idUser, out _); // выход Юзера из комнаты сообщений по idUser 

        if (!string.IsNullOrEmpty(idUser) && UsersToChatHub.ContainsKey(idUser))
            UsersToChatHub.TryRemove(idUser, out _); // выход Юзера вообще по idUser

        return result;
    }

    #endregion

    #region определения статуса нахождения пользователя в chatHub

    /// <summary>
    ///  ✅ js chat.server.statusUserToUsersToChatHub(string name)
    /// </summary>
    /// <param name="name">ID Юзера</param>
    /// <returns> результат</returns>
    public string StatusUserToUsersToChatHub(string name)
    {
        return UsersToChatHub.ContainsKey(name) ? C.TextOk : C.TextErrors;
    }

    #endregion

    #region определения статуса нахождения пользователя в Комнате Сообщений

    /// <summary>
    ///  ✅ js chat.server.statusUsersToRoom(string name)
    /// </summary>
    /// <param name="name">ID Юзера</param>
    /// <returns> результат</returns>
    public string StatusUsersToRoom(string name)
    {
        return UsersRoom.ContainsKey(name) ? C.TextOk : C.TextErrors;
    }

    #endregion

    #region отправить сообщение на Сервер - что все нормально статус у Сообщения ->> readed

    /// <summary>
    /// отправить сообщение на Сервер - что все нормально статус у Сообщения ->> readed <br />
    /// chat.client.updateStatusMessage(string jsonMessage);
    /// </summary>
    /// <param name="jsonStatusMessage">StatusMessage</param>
    /// <returns></returns>
    public async Task UpdateMessageStatus(string jsonStatusMessage)
    {
        await Clients.Others
            .UpdateStatusMessage(jsonStatusMessage); // chat.client.updateStatusMessage(currentUserId);
    }

    #endregion
}

public interface IChatHub
{
    Task GetMessage(string jsonMessage);

    Task SendUpdateRooms(string jsonMessage);
    Task SendSystemMessageAndUpdateRooms(string jsonMessage);
    Task UpdateStatusMessage(string jsonStatusMessage);
    Task UpdateUsersToChatHub(string name);
    Task SendReguestToConnectToTelegram(string jsonMessage);
    Task LeaveRoom(string name, string roomId);
    Task UpdateUnreadDealsHistoryCount(string unreadDealsHistoryCount, string jsonMessage);
    Task Disconnected(int idUser);
    Task DisconnectedUserFromChatHub(int idUser);
    Task UserJoinRoom(string name, string roomId);
    Task SendMessageAndUpdateRooms(string jsonMessage);
    Task SendMessageForPageShow(string jsonMessage);
    Task ChangeDataAdsOffersMoscowTime(string jsonMessage);
    Task SendToChatHubMessage(string jsonMessage);
    Task ShowAlert(int adId);
    Task SendMessageToChatHubForPageShow(string jsonMessage);
    Task SendToChatHubSystemMessage(string jsonMessage);
}
/*

    Message message = JsonConvert.DeserializeObject<Message>(jsonStatusMessage);

    await Clients.Group(Convert.ToString(message.RoomId)).sendUpdateRooms(jsonMessage); // отослать всем в группе "message.RoomId"
    await Clients.Client(contextConnectionId).sendUpdateRooms(jsonMessage); ->> отослать клиенту с определённым идентификатором соединения

    Clients.All.send(message);// разослать всем
    Clients.Others.send(message);// всем, кроме меня
    Clients.AllExcept(Context.ConnectionId).send(message);// всем, кроме определённого идентификатора соединения
    Clients.Caller.send(message);// тому, кто прислал
    Clients.Group("foo").send(message);// отослать всем в группе "foo"
    Clients.OthersInGroup("foo").send(message);// отослать всем из группы "foo", кроме того кто прислал
    Clients.Group("foo", Context.ConnectionId).send(message);// отослать всем из группы "foo", кроме определённого идентификатора соединения
    Clients.Client(Context.ConnectionId).send(message);// отослать клиенту с определённым идентификатором соединения

*/