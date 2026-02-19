using ChatFreeCore.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{
    /// <summary>
    /// таблица с данными Юзеров
    /// <seealso cref="UserEntityConfiguration"/>
    /// </summary>

    [Table("users", Schema = "dbo")]
    public class User
    {
        /// <summary>
        /// Id записи ЮЗЕРА
        /// </summary>
        [Key, Column("id")]
        public int Id { get; set; }
        /// <summary>
        /// Произвольное Имя пользователя
        /// </summary>
        [Column("contactname")]
        public required string ContactName { get; set; }
        /// <summary>
        /// емайл пользователя
        /// </summary>
        [Required(AllowEmptyStrings = false, ErrorMessage = @"Пожалуйста введите адрес электронной почты (e-mail)")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", ErrorMessage = "Некорректный адрес электронной почты (e-mail)")]
        [StringLength(50, ErrorMessage = @"Email должен быть меньше 50-ти символов")]
        [Column("email")]
        public required string Email { get; set; }
        [Column("password")]
        public required string Password { get; set; }
        [Column("opendialogrespondentids")]
        public List<User>? RegularClients { get; set; }
        [Column("currentpespondentid")]
        public int CurrentRespondentId { get; set; }
        [Column("created")]
        public DateTime Created { get; set; }
        [Column("emailconfirmed")]
        public bool EmailConfirmed { get; set; }
        [Column("subscribeuntildate")]
        public DateTime? SubscribeUntilDate { get; set; }
        [Column("deleted")]
        public bool Deleted { get; set; }
        [Column("moderateresultid")]
        public ModerateResults ModerateResult { get; set; }
        /// <summary>
        /// True or False => закрытый профиль
        /// </summary>
        [Column("closeprofile")]
        public bool CloseProfile { get; set; }
        /// <summary>
        /// Дата и время, когда пользователь был на сайте
        /// </summary>
        [Column("lastonline")]
        public DateTime LastOnline { get; set; }

        /// <summary>
        /// для подтверждения e-mail нового пользователя
        /// </summary>
        [Column("verificationcode")]
        public string? VerificationCode { get; set; }

        /// <summary>
        /// логотип пользователя
        /// </summary>
        [Column("userlogourl")]
        public string? UserLogoUrl { get; set; }

        /// <summary>
        /// Cookies["ASP.NET_SessionId"].Value пользователя
        /// </summary>
        [Column("generatesessionid")]
        public string? GenerateSessionId { get; set; }

        /// <summary>
        /// время входа нас сайт Пользователя
        /// для контроля времени работы на сайте
        /// </summary>
        [Column("lastonlinedate")]
        public DateTime LastOnlineDate { get; set; }


        /// <summary>
        /// Дата и время, когда пользователь загрузил для 
        /// проверки новый файл логотипа
        /// </summary>
        [Column("userlogodate")]
        public DateTime? UserLogoDate { get; set; }

        /// <summary>
        /// факт подтверждения логотипа пользователя
        /// </summary>
        [Column("moderateresultlogo")]
        public ModerateResults ModerateResultLogo { get; set; }

        /// <summary>
        /// Каждый клиент, подключающийся к концентратору, передает уникальный идентификатор соединения.  <br />
        /// Это значение можно получить в Context.ConnectionId свойстве контекста концентратора.
        /// </summary>
        [Column("connectionid")]
        public string? ConnectionId { get; set; }


        /// <summary>
        /// True or False =>  Разрешены ли Push уведомления <br />
        /// для подписки на пуш уведомления 
        /// </summary>
        [Column("pushprofile")]
        public bool PushProfile { get; set; }

        /// <summary>
        /// True or False => закрытый профиль для отправки сообщений на емайл
        /// </summary>
        [Column("emailalert")]
        public bool EmailAlert { get; set; }



        ///********************************************************************************************/
        ///*****                               вычисляемые поля                                  ******/
        ///********************************************************************************************/
        //#region вычисляемые поля:
        //public bool IsOnline => (DateTime.UtcNow - LastOnline).Seconds <= 1;

        //public bool SubscribeIsActive
        //{
        //    get
        //    {
        //        if (SubscribeUntilDate == null)
        //            return false;

        //        return DateTime.UtcNow <= SubscribeUntilDate.Value;
        //    }
        //}
        //public string SmallPhotoUrl => ModerateResultLogo == ModerateResults.Accepted && UserLogoUrl != PhotoHelper.NoLogoImageUrl ? C.SiteUrlClear + PhotoHelper.DirectoryLogosAccept(Id) + UserLogoUrl : PhotoHelper.NoLogoImageUrl;
        ///// <summary>
        ///// Иконка для отображение в Пуш сообщениях
        ///// </summary>
        //public string PushIcon => ModerateResultLogo == ModerateResults.Accepted && UserLogoUrl != PhotoHelper.NoLogoImageUrl ? PhotoHelper.DirectoryLogosAccept(Id) + UserLogoUrl : "/ico/logosmall.png";
        //public int UnreadMessagesCount { get; set; }
        //public string Url => C.SiteUrlClear + "/User/Profile/" + Id;
        ///// <summary>
        ///// Является ли пользователь Системными сообщениями, используется в Dialog.js, не удалять
        ///// </summary>
        //public bool IsSystemNotifications => Id == C.SystemNotificationsUserId;
        ///// <summary>
        ///// Является ли пользователь технической поддержкой
        ///// </summary>
        //public bool IsSupport => Id == C.SupportUserId;
        ////для страницы логина
        //public string ErrorMessage { get; set; }
        ///// <summary>
        ///// для поиска в профиле
        ///// </summary>
        //public List<User> AllUsers { get; set; }
        ///// <summary>
        ///// мини-чаты в беззвучном режиме
        ///// </summary>
        //public bool ChatBoxIsSilent { get; set; }

        ///// <summary>
        ///// список комнат в которых участвует Юзер
        ///// </summary>
        //public List<Room> Rooms { get; set; }
        //public bool IsRoot
        //{
        //    get
        //    {
        //        var separatorCharacter = ',';
        //        var rootIds = System.Configuration.ConfigurationManager.AppSettings["rootIds"].Split(separatorCharacter);
        //        return rootIds.Contains(Id.ToString());
        //    }
        //}

        //#endregion

    }

    //public class UserCompanion
    //{
    //    public int Id { get; set; } 
    //    public int UserId { get; set; }
    //    public string ContactName { get; set; }
    //    public int CompanionStatusId { get; set; }
    //    public string UserLogoUrl { get; set; }
    //    public ModerateResults ModerateResultLogo { get; set; }
    //    public string RoomName { get; set; }



    //    /********************************************************************************************/
    //    /*****                               вычисляемые поля                                  ******/
    //    /********************************************************************************************/
    //    #region вычисляемые поля:
    //    public string SmallPhotoUrl =>  ModerateResultLogo == ModerateResults.Accepted && UserLogoUrl != PhotoHelper.NoLogoImageUrl ? C.SiteUrlClear + PhotoHelper.DirectoryLogosAccept(Id) + UserLogoUrl : PhotoHelper.NoLogoImageUrl;
    //    public bool IsMyReguest => Id != UserId;
    //    #endregion
    //}

}