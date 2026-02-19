using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{
    [Table("rooms", Schema = "dbo")]
    public class Room
    {
        [Key, Column("id")]
        public int Id { get; set; }
        /// <summary>
        /// Дата создания комнаты
        /// </summary>
        [Column("created")]
        public DateTime Created { get; set; }
        /// <summary>
        /// Наименование комнаты
        /// </summary>
        [Column("roomname")]
        public required string RoomName { get; set; }
        /// <summary>
        /// Признак активна или нет 
        /// </summary>
        [Column("isactive")]
        public bool IsActive { get; set; }

        /// <summary>
        /// UserId участника группы <br />
        /// который создал группу<br />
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
        /// Список сообщений
        /// </summary>
        [Column("mesages")]
        public List<Message>? Messages { get; set; }
    }
}