using ChatFreeCore.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ChatFreeCore.Models.Entities
{
    [Table("messages", Schema = "dbo")]
    public class Message
    {
        [Key, Column("id")]
        public int Id { get; set; }
        /// <summary>
        /// Отправитель
        /// </summary>
        [Column("senderid")]
        public int SenderId { get; set; }
        /// <summary>
        /// Получатель
        /// </summary>
        [Column("recipientid")]
        public int RecipientId { get; set; }
        /// <summary>
        /// Текст сообщения
        /// </summary>
        [Column("text")]
        public required string Text { get; set; }
        /// <summary>
        /// Текст сервисного сообщения
        /// </summary>
        [Column("texthtml")]
        public required string TextHtml { get; set; }
        /// <summary>
        /// Дата_Время отправки сообщения
        /// </summary>
        [Column("date")]
        public DateTime Date { get; set; }
        /// <summary>
        /// Признак == Прочитано Или Нет Сообщение
        /// </summary>
        [Column("isread")]
        public bool IsRead { get; set; }
        /// <summary>
        /// Отправитель сообщения 
        /// </summary>
        [Column("sender")]
        public required User Sender { get; set; }
        /// <summary>
        /// Приклепленные файлы
        /// </summary>
        [Column("files")]
        public List<UserFile>? Files { get; set; }
        /// <summary>
        /// Направление сообщения <br />
        /// или отправленное == outgoing <br />
        /// или полученное == incoming
        /// </summary>
        [Column("direction")]
        public required string Direction { get; set; }
        /// <summary>
        /// загружается на клиент
        /// </summary>
        [Column("isloadedtoclient")]
        public bool IsLoadedToClient { get; set; }
        /// <summary>
        /// Отправитель сообщения Лого
        /// </summary>
        [Column("senderlogourl")]
        public string? SenderLogoUrl { get; set; }
        /// <summary>
        /// Сообщение о добавление в список партнеров Пользователю с этим Id
        /// </summary>
        [Column("requestprofileuserid")]
        public int RequestProfileUserId { get; set; }
        /// <summary>
        /// Статус принятого решения по запросу на добавление в Партнеры
        /// </summary>
        [Column("isrequestregularclientstatus")]
        public int IsRequestRegularClientStatus { get; set; }

        /// <summary>
        /// Статус сообщения <br />
        /// ✅ sent = 0 сообщения со статусом ОТПРАВЛЕНО <br />
        /// ✅ delivered = 1 сообщения со статусом ДОСТАВЛЕНО <br />
        /// ✅ readed = 2 сообщения со статусом ПРОЧИТАНО
        /// </summary>
        [Column("messagestatusid")]
        public MessageStatuses MessageStatusId { get; set; }

        ///*********** ВЫЧИСЛЯЕМЫЕ ПОЛЯ  ****************/
        //public string DateShortString => Date.ToShortDateString();
    }
}