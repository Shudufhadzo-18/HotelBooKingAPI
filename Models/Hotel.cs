namespace HotelBooKingAPI.Models
{
	public class Hotel
	{
		public int Id { get; set; }
		public String Name { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public double Rating { get; set; }
		//Navigation
		public ICollection<Room>? Rooms {get;set;}

	}
}
