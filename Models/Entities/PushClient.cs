using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{
    /// <summary>
    /// таблица с данными Юзеров <br/>
    /// которые подписались на push уедомления 
    /// </summary>
    [Table("pushclients", Schema = "dbo")]
    public class PushClient
    {
        /// <summary>
        /// Id записи ЮЗЕРА
        /// </summary>
        [Key, Column("id")]
        public int Id { get; set; }
        /// <summary>
        /// имя юзера 
        /// </summary>
        [Column("client")]
        public required string Client { get; set; }
        /// <summary>
        /// Subscription
        /// </summary>
        [Column("subscription")]
        public required string Subscription  { get; set; }
        /// <summary>
        /// Endpoint
        /// </summary>
        [Column("endpoint")]
        public required string Endpoint   { get; set; }
        /// <summary>
        /// P256DH
        /// </summary>
        [Column("p256dh")]
        public required string P256DH { get; set; }
        /// <summary>
        /// Auth
        /// </summary>
        [Column("auth")]
        public required string Auth { get; set; }
    }
}