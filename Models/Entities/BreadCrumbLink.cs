namespace ChatFreeCore.Models.Entities
{
    public class BreadCrumbLink
	{
		public required string Url { get; set; }
		public required string Text { get; set; }
		public required string Title { get; set; }
		public bool EndPoint { get; set; }
	}
}
