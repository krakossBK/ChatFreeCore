using ChatFreeCore.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ChatFreeCore.Models.Entities
{
    [Table("files", Schema = "dbo")]
    public class UserFile
    {
        [Key, Column("id")]
        public int Id { get; set; }
        [Column("userid")]
        public int UserId { get; set; }
        [Column("messageid")]
        public int MessageId { get; set; }
        [Column("name")]
        public required string Name { get; set; }
        [Column("extension")]
        public required string Extension { get; set; }
        [Column("added")]
        public DateTime Added { get; set; }
        [Column("changed")]
        public DateTime? Changed { get; set; }
        [Column("moderateresult")]
        public ModerateResults ModerateResult { get; set; }

        //#region  Вычисляемые поля
        //public string NameWithExtension
        //{
        //    get
        //    {
        //        if (Name != null && Extension != null)
        //            return $"{Name}.{Extension}";
        //        else
        //            return "";
        //    }
        //}
        //private string RelativePath
        //{
        //    get
        //    {
        //        return $"DContent/user-files/{UserId / 1000}/{UserId}/{MessageId}/{NameWithExtension}";
        //    }
        //}

        //public string FullPath
        //{
        //    get
        //    {
        //        return AppDomain.CurrentDomain.BaseDirectory + RelativePath;
        //    }
        //}

        //public string Url
        //{
        //    get
        //    {
        //        var param = Changed > Added ? "?p=" + System.Text.RegularExpressions.Regex.Replace(Changed.ToString(), @"\D*", "") : "";

        //        return C.SiteUrl + RelativePath + param;
        //    }
        //}
        //#endregion
    }
}