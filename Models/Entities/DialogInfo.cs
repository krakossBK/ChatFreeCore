using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatFreeCore.Models.Entities
{
    /// <summary>
    /// Информация по конкретному диалогу для страницы User/Rooms <br />
    /// для хранения информации об удалении Диалога между пользователями <br />
    /// и только больше ничего  <br />
    /// and ???? 
	/// возможно для того что формировать страницу Rooms.cshtml 
	/// разбираюсь - 20230616 
    /// </summary>
    [Table("dialoginfos", Schema = "dbo")]
	public class DialogInfo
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
		[Column("respondentid")]
		public int RespondentId { get; set; }

		/// <summary>
		/// Id последнего сообщения в данном чате <br />
		/// между собеседнниками
		/// </summary>
		[Column("showmessagesfromid")]
		public int ShowMessagesFromId { get; set; }
	}
}