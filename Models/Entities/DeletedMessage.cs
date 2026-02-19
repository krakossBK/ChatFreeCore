using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ChatFreeCore.Models.Entities
{
    [Table("deletedmessages", Schema = "dbo")]
	public class DeletedMessage
	{
		[Key, Column("id")]
		public int Id { get; set; }
		[Column("userid")]
		public int UserId { get; set; }
		[Column("dialogwitchuserid")]
		public int DialogWithUserId { get; set; }
		[Column("messageid")]
		public int MessageId { get; set; }
	}
}