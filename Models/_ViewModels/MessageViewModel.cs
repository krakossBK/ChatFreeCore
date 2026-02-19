using ChatFreeCore.AppCode;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;

namespace ChatFreeCore.Models._ViewModels;

public class MessageViewModel
{
    public int Id { get; set; }

    /// <summary>
    /// Отправитель
    /// </summary>
    public int SenderId { get; set; }

    /// <summary>
    /// Получатель
    /// </summary>
    public int RecipientId { get; set; }

    /// <summary>
    /// Текст сообщения
    /// </summary>
    public required string Text { get; set; }

    /// <summary>
    /// Текст сервисного сообщения
    /// </summary>
    public required string TextHtml { get; set; }

    /// <summary>
    /// Дата_Время отправки сообщения
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Признак == Прочитано Или Нет Сообщение
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Является ли сообщение - сообщением о подтверждении контракта
    /// </summary>
    public bool IsReviewContractNotification { get; set; }

    /// <summary>
    /// Просмотрен ли запрос на контракт и принято ли решение по нему?
    /// </summary>
    public bool IsContractReviewed { get; set; }

    /// <summary>
    /// Id результата проверки контракта Подтвержден/Отклонен (используется enum ReviewContractResults)
    /// </summary>
    public int ReviewContractResultId { get; set; }

    /// <summary>
    /// Истекло ли время для принятия контракта
    /// </summary>
    public bool IsTimeToReviewContractElapsed { get; set; }

    /// <summary>
    /// Номер Предложения в данном сообщении
    /// </summary>
    public int OfferId { get; set; }

    /// <summary>
    /// Номер Объявления в данном сообщении <br />
    /// если он указан то в сообщение используются ссылки hyperLink
    /// </summary>
    public int AdId { get; set; }

    /// <summary>
    /// Id Пользователя отправившего заявку на участие в закрытом Объвлении
    /// </summary>
    public int RequestJoinAdFromUserId { get; set; }

    /// <summary>
    /// Заявка на участие в закрытом объявлении принята?
    /// </summary>
    public bool? RequestJoinAdAccepted { get; set; }

    /// <summary>
    /// Истекло ли время для принятия заявки на участие в закрытом объявлении
    /// </summary>
    public bool IsTimeToRequestJoinAdElapsed { get; set; }

    /// <summary>
    /// Отправитель и все его данные
    /// </summary>
    public required User Sender { get; set; }

    //public List<UserFileViewModel> Files { get; set; }
    public required string Direction { get; set; }
    public bool IsLoadedToClient { get; set; }
    public required string SenderLogoUrl { get; set; }
    /// <summary>
    /// признак того что сообщение должно содержать ссылку на Юзера или Объявление
    /// </summary>
    public bool IsHtml => SenderId == C.NotificationsSystemUserId || AdId > 0;

    /// <summary>
    /// Id Пользователя который отправил Запрос на добавление <br />
    /// в Постоянные Клиенты для получателя этого Сообщения (RecipientId)
    /// </summary>
    public int RequestProfileUserId { get; set; }

    /// <summary>
    /// Статус принятого решения по запросу на добавление в Партнеры
    /// </summary>
    public int IsRequestRegularClientStatus { get; set; }
   

    /// <summary>
    /// Статус  Сообщения <br />
    /// отправлено sent = 0 <br />
    /// доставлено delivered = 1 <br />
    /// прочитано readed = 2
    /// </summary>
    public int MessageStatusId { get; set; }

    /// <summary>
    /// Признак == Прочитано Или Нет Сообщение впервые  <br />
    /// Если показатель непрочитанных сбрасывается сразу после первого перехода. <br />
    /// Тогда цвет должен меняться после второго перехода в диалог <br />
    /// </summary>
    public bool FirstRead { get; set; }

    /// <summary>
    /// Id комнаты сообщений в которой общаются Юзеры  <br />
    //  пример - from 50, to 32, ad 0
    /// </summary>
    public int RoomId { get; set; }


    /*********** ВЫЧИСЛЯЕМЫЕ ПОЛЯ  ****************/

    /// <summary>
    /// Фото NotificationsSystemUser
    /// </summary>
    public required string SmallPhotoUrlSystemUser { get; set; }// => _appContext.GetUser(C.NotificationsSystemUserId).SmallPhotoUrl; //throw new NotImplementedException();

    /// <summary>
    /// Краткий формат Дата отправки сообщения  <br />
    /// для файла chat.js
    /// </summary>
    public string DateShortString => Date.ToShortDateString();

    #region Обработка результата принятия решения по запросу на добавление в Партнеры

    /// <summary>
    /// True Or False  <br />
    /// отправлен ли запрос на добавление в Партнеры  <br />
    /// для файла chat.js
    /// </summary>
    public bool CompanionStatusSent => IsRequestRegularClientStatus == (int)CompanionStatuses.Sent;

    /// <summary>
    /// True Or False  <br />
    /// запрос на добавление в Партнеры <br />
    /// Отказано<br />
    /// для файла chat.js
    /// </summary>
    public bool CompanionStatusDenied => IsRequestRegularClientStatus == (int)CompanionStatuses.Denied;

    /// <summary>
    /// True Or False  <br />
    /// запрос на добавление в Партнеры <br />
    /// Разрешено <br />
    /// для файла chat.js
    /// </summary>
    public bool CompanionStatusConfirmed => IsRequestRegularClientStatus == (int)CompanionStatuses.Confirmed;

    /// <summary>
    /// True Or False  <br />
    /// запрос на добавление в Партнеры <br />
    /// удален инициатором запроса <br />
    /// для файла chat.js
    /// </summary>
    public bool CompanionStatusIsDelete => IsRequestRegularClientStatus == (int)CompanionStatuses.IsDelete;

    #endregion

    

    /// <summary>
    /// MessageId запроса на добавление в партнеры
    /// </summary>
    public int MessageIdRequestFromPartner { get; set; }

    public bool IsDeleted { get; set; }

    
}