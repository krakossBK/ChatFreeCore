using ChatFreeCore.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{
	/*
	 id int4,
	userid int4 NOT NULL,
	companionid int4 NOT NULL,
	companionstatusid int4 NULL DEFAULT 0,
	groupname varchar NOT NULL
	 */
	/// <summary>
	/// Информация по собесединикам каждого Юзера 
	/// </summary>
	[Table("companions", Schema = "dbo")]
	public class Companion
	{
		[Key, Column("id")]
		public int Id { get; set; }

		/// <summary>
		/// Пользователь, который просматривает страницу
		/// </summary>
		[Column("userid")]
		public int UserId { get; set; }

		/// <summary>
		/// Id пользователя, с которым диалог <br />
		/// то есть собесединика 
		/// </summary>
		[Column("companionid")]
		public int CompanionId { get; set; }

        /// <summary>
        /// Статус партнера <br />
        /// Запрос отправлен (RequestSent = 1) <br />
        /// Отказано (Denied = 2) <br />
        /// Запрос подтвержден (RequestConfirmed = 3) <br />
        /// Пользователь удалил самостоятельно клиента из списка Партнеров (IsDelete = 4)
        /// </summary>
        [Column("companionstatusid")]
        public CompanionStatuses CompanionStatusId { get; set; }

        /// <summary>
        /// Название roomname для стыковки ЮЗЕРОВ в чате Один-НА-Один
        /// </summary>
        [Column("roomname")]
		public required string RoomName { get; set; }
	}
}
