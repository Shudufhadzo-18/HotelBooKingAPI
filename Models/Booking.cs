namespace HotelBooKingAPI.Models
{
	public class Booking
	{
	    public int Id { get; set; }
		public int RoomId { get; set; }
		public string CustomerName { get; set; } = string.Empty;
		public DateTime CheckInDate { get; set; }
		public DateTime CheckOutDate { get; set; }
		public string Status { get; set; } = "Confirmed";

	//Navigation
	public Room? Room { get; set; }

	}
}
