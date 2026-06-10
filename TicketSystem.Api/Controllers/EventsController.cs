using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Api.Data;
using TicketSystem.Api.Models;

namespace TicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
        {
            return await _context.Events.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound("Мероприятие не найдено");

            return eventItem;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event eventItem)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(eventItem.Title))
                    return BadRequest("Название обязательно");

                if (eventItem.EventDate == default)
                    eventItem.EventDate = DateTime.Now;

                if (string.IsNullOrWhiteSpace(eventItem.VenueType))
                    eventItem.VenueType = eventItem.Place;

                if (string.IsNullOrWhiteSpace(eventItem.Place))
                    eventItem.Place = eventItem.VenueType;

                _context.Events.Add(eventItem);

                await _context.SaveChangesAsync();

                if (eventItem.VenueType == "Концертный зал")
                {
                    var seats = GenerateConcertHallSeats(eventItem.Id);

                    _context.EventSeats.AddRange(seats);

                    await _context.SaveChangesAsync();
                }

                return Ok(eventItem);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, Event eventItem)
        {
            try
            {
                if (id != eventItem.Id)
                    return BadRequest("Неверный идентификатор мероприятия");

                var existingEvent = await _context.Events.FindAsync(id);

                if (existingEvent == null)
                    return NotFound("Мероприятие не найдено");

                existingEvent.Title = eventItem.Title;
                existingEvent.Description = eventItem.Description;
                existingEvent.EventDate = eventItem.EventDate;
                existingEvent.Place = eventItem.Place;
                existingEvent.TicketPrice = eventItem.TicketPrice;
                existingEvent.TotalTickets = eventItem.TotalTickets;
                existingEvent.PosterImage = eventItem.PosterImage;
                existingEvent.VenueType = eventItem.VenueType;

                if (string.IsNullOrWhiteSpace(existingEvent.VenueType))
                    existingEvent.VenueType = existingEvent.Place;

                if (string.IsNullOrWhiteSpace(existingEvent.Place))
                    existingEvent.Place = existingEvent.VenueType;

                var hasSeats = await _context.EventSeats
                    .AnyAsync(s => s.EventId == existingEvent.Id);

                if (existingEvent.VenueType == "Концертный зал" && !hasSeats)
                {
                    var seats = GenerateConcertHallSeats(existingEvent.Id);

                    _context.EventSeats.AddRange(seats);
                }

                await _context.SaveChangesAsync();

                return Ok(existingEvent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            try
            {
                var eventItem = await _context.Events.FindAsync(id);

                if (eventItem == null)
                    return NotFound("Мероприятие не найдено");

                var eventSeats = await _context.EventSeats
                    .Where(s => s.EventId == id)
                    .ToListAsync();

                _context.EventSeats.RemoveRange(eventSeats);

                var tickets = await _context.Tickets
                    .Where(t => t.EventId == id)
                    .ToListAsync();

                _context.Tickets.RemoveRange(tickets);

                var orders = await _context.Orders
                    .Where(o => o.EventId == id)
                    .ToListAsync();

                _context.Orders.RemoveRange(orders);

                _context.Events.Remove(eventItem);

                await _context.SaveChangesAsync();

                return Ok("Мероприятие и связанные данные удалены");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private List<EventSeat> GenerateConcertHallSeats(int eventId)
        {
            var seats = new List<EventSeat>();

            for (int row = 1; row <= 2; row++)
            {
                for (int seat = 1; seat <= 20; seat++)
                {
                    seats.Add(new EventSeat
                    {
                        EventId = eventId,
                        RowNumber = row,
                        SeatNumber = seat,
                        Sector = "Партер",
                        Status = "Свободно"
                    });
                }
            }

            for (int row = 3; row <= 12; row++)
            {
                for (int seat = 1; seat <= 26; seat++)
                {
                    seats.Add(new EventSeat
                    {
                        EventId = eventId,
                        RowNumber = row,
                        SeatNumber = seat,
                        Sector = "Партер",
                        Status = "Свободно"
                    });
                }
            }

            for (int row = 13; row <= 16; row++)
            {
                for (int seat = 1; seat <= 25; seat++)
                {
                    seats.Add(new EventSeat
                    {
                        EventId = eventId,
                        RowNumber = row,
                        SeatNumber = seat,
                        Sector = "Балкон",
                        Status = "Свободно"
                    });
                }
            }

            for (int row = 17; row <= 20; row++)
            {
                for (int seat = 1; seat <= 13; seat++)
                {
                    seats.Add(new EventSeat
                    {
                        EventId = eventId,
                        RowNumber = row,
                        SeatNumber = seat,
                        Sector = "Балкон",
                        Status = "Свободно"
                    });
                }
            }

            return seats;
        }
    }
}