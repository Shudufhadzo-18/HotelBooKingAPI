using Microsoft.EntityFrameworkCore;
using HotelBooKingAPI.Models;
namespace HotelBooKingAPI.Data
{
	public class ApplicationDbContext:DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
		public DbSet<Hotel> Hotels { get; set; }
		public DbSet<Room> Rooms { get; set; }
		public DbSet<Booking> Bookings { get; set; }
	}
}
