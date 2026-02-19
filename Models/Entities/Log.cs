using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ChatFreeCore.Models.Entities
{
    [Table("logs", Schema = "dbo")]
	public class Log
	{
		[Key, Column("id")]
		public int ID { get; set; }
		[Column("logtypeid")]
		public int LogTypeID { get; set; }
		[Column("time")]
		public DateTime Time { get; set; }
		[Column("message")]
		public required string Message { get; set; }
	}
}