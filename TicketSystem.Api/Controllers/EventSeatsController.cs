using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Api.Data;
using TicketSystem.Api.Models;

namespace TicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventSeatsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventSeatsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<EventSeat>>> GetSeatsByEvent(int eventId)
        {
            var seats = await _context.EventSeats
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync();

            return Ok(seats);
        }

        [HttpPost("block/{seatId}")]
        public async Task<IActionResult> BlockSeat(int seatId)
        {
            var seat = await _context.EventSeats.FindAsync(seatId);

            if (seat == null)
                return NotFound("Место не найдено");

            if (seat.Status == "Продано")
                return BadRequest("Нельзя заблокировать проданное место");

            seat.Status = "Заблокировано";
            await _context.SaveChangesAsync();

            return Ok(seat);
        }

        [HttpPost("unblock/{seatId}")]
        public async Task<IActionResult> UnblockSeat(int seatId)
        {
            var seat = await _context.EventSeats.FindAsync(seatId);

            if (seat == null)
                return NotFound("Место не найдено");

            if (seat.Status == "Продано")
                return BadRequest("Нельзя разблокировать проданное место");

            seat.Status = "Свободно";
            await _context.SaveChangesAsync();

            return Ok(seat);
        }

        [HttpPost("blockMany")]
        public async Task<IActionResult> BlockMany([FromBody] SeatIdsRequest request)
        {
            var seats = await _context.EventSeats
                .Where(s => request.SeatIds.Contains(s.Id))
                .ToListAsync();

            foreach (var seat in seats)
            {
                if (seat.Status != "Продано")
                    seat.Status = "Заблокировано";
            }

            await _context.SaveChangesAsync();

            return Ok("Выбранные места заблокированы");
        }

        [HttpPost("unblockMany")]
        public async Task<IActionResult> UnblockMany([FromBody] SeatIdsRequest request)
        {
            var seats = await _context.EventSeats
                .Where(s => request.SeatIds.Contains(s.Id))
                .ToListAsync();

            foreach (var seat in seats)
            {
                if (seat.Status != "Продано")
                    seat.Status = "Свободно";
            }

            await _context.SaveChangesAsync();

            return Ok("Выбранные места разблокированы");
        }
    }

    public class SeatIdsRequest
    {
        public List<int> SeatIds { get; set; } = new();
    }
}