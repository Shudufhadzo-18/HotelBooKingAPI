using Microsoft.AspNetCore.Mvc;
using HotelBooKingAPI.Data;
using HotelBooKingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooKingAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class BookingsController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		public BookingsController(ApplicationDbContext context)
		{
			_context = context;
		}

		// ✅ Create Booking
		[HttpPost]
		public async Task<ActionResult<Booking>> CreateBooking([FromBody] Booking booking)
		{
			var room = await _context.Rooms.FindAsync(booking.RoomId);

			if (room == null)
			{
				return NotFound("Room not found.");
			}

			// ✅ Check if room is already booked for given dates
			var hasOverlap = await _context.Bookings
				.AnyAsync(b => b.RoomId == booking.RoomId &&
							   b.Status == "Confirmed" &&
							   !(booking.CheckOutDate <= b.CheckInDate || booking.CheckInDate >= b.CheckOutDate));

			if (hasOverlap)
			{
				return BadRequest("Room is already booked for the selected dates.");
			}

			booking.Status = string.IsNullOrEmpty(booking.Status) ? "Confirmed" : booking.Status;

			_context.Bookings.Add(booking);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
		}

		// ✅ Get booking by Id
		[HttpGet("{id}")]
		public async Task<ActionResult<Booking>> GetBookingById(int id)
		{
			var booking = await _context.Bookings
				.Include(b => b.Room)
				.FirstOrDefaultAsync(b => b.Id == id);

			if (booking == null)
			{
				return NotFound("Booking not found.");
			}

			return Ok(booking);
		}

		// ✅ Cancel booking (free the room automatically)
		[HttpDelete("{id}")]
		public async Task<IActionResult> CancelBooking(int id)
		{
			var booking = await _context.Bookings.FindAsync(id);
			if (booking == null) return NotFound();

			booking.Status = "Cancelled"; // mark booking as cancelled
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}