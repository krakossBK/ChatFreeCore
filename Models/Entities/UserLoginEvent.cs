using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{

    /// <summary>
    /// Данные о событии успешной авторизации пользователя на сайте
    /// </summary> 
    [Table("userloginevents", Schema = "dbo")]
    public class UserLoginEvent
    {
        /// <summary>
        /// Id события в таблице userloginevents в БД
        /// </summary>       
        [Key, Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// Id пользователя, который авторизовался на сайте
        /// </summary>       
        [Column("userid")]
        public int UserId { get; set; }

        /// <summary>
        /// IP с которого пользователь, авторизовался на сайте
        /// </summary>       
        [Column("ip")]
        public required string IP { get; set; }

        /// <summary>
        /// Название браузера пользователя
        /// </summary>       
        [Column("browsername")]
        public required string BrowserName { get; set; }

        /// <summary>
        /// Дата и время успешной авторизации пользователя на сайте (по Гринвичу)
        /// </summary>       
        [Column("сreated")]
        public DateTime Created { get; set; }
    }
}