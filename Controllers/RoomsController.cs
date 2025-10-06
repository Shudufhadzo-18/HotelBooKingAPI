using Microsoft.AspNetCore.Mvc;
using HotelBooKingAPI.Data;
using HotelBooKingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooKingAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RoomsController:ControllerBase
	{
		private readonly ApplicationDbContext _context;

		public RoomsController(ApplicationDbContext context)
		{
			_context = context;
		}
		[HttpGet("{hotelId}")]
		public async Task<ActionResult<IEnumerable<Room>>> GetRooms(int hotelId)
		{
			return await _context.Rooms.Where(r => r.HotelId == hotelId).ToListAsync();
		}
		[HttpPost]
		public async Task<ActionResult<Room>> CreateRoom(Room room)
		{
			_context.Rooms.Add(room);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetRooms), new { hotelId = room.HotelId }, room);
		}
	}
}
