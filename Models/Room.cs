using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace HotelBooKingAPI.Models
{
	public class Room
	{
		
		public int Id { get; set; }
		public int HotelId { get; set; }
		public string RoomNumber { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		[Precision(18, 2)]
		public decimal Price { get; set; }
		public bool IsAvailable { get; set; }

		//Navigation
		public Hotel? Hotel { get; set; }
		[JsonIgnore]  // prevent cycles
		public ICollection<Booking>? Bookings { get; set; }
	}
}
