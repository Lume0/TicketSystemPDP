using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Api.Data;
using TicketSystem.Api.Models;
using TicketSystem.Api.Service;

namespace TicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public OrdersController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Event)
                .ToListAsync();
        }

        [HttpPost("buy")]
        public async Task<IActionResult> BuyTicket([FromBody] BuyTicketRequest request)
        {
            if (request.Quantity <= 0)
                return BadRequest("Количество билетов должно быть больше 0");

            var eventItem = await _context.Events.FindAsync(request.EventId);

            if (eventItem == null)
                return NotFound("Мероприятие не найдено");

            if (eventItem.TotalTickets <= 0)
                return BadRequest("Билеты на данное мероприятие закончились");

            if (request.Quantity > eventItem.TotalTickets)
                return BadRequest($"Недостаточно билетов. Осталось только: {eventItem.TotalTickets}");

            var customer = new Customer
            {
                FullName = request.FullName,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            var order = new Order
            {
                CustomerId = customer.Id,
                EventId = eventItem.Id,
                OrderDate = DateTime.Now,
                Quantity = request.Quantity,
                TotalPrice = eventItem.TicketPrice * request.Quantity,
                SelectedSeats = null,
                Status = "Оплачен"
            };

            _context.Orders.Add(order);

            eventItem.TotalTickets -= request.Quantity;

            await _context.SaveChangesAsync();

            for (int i = 1; i <= request.Quantity; i++)
            {
                var ticket = new Ticket
                {
                    EventId = eventItem.Id,
                    OrderId = order.Id,
                    TicketNumber = $"T-{DateTime.Now:yyyyMMddHHmmss}-{i}",
                    Status = "Продан",
                    Price = eventItem.TicketPrice
                };

                _context.Tickets.Add(ticket);
            }

            await _context.SaveChangesAsync();

            string message = "Билеты успешно куплены. PDF-билет отправлен на указанную почту.";

            try
            {
                await _emailService.SendTicketEmail(
                    customer.Email,
                    customer.FullName,
                    eventItem.Title,
                    eventItem.EventDate,
                    string.IsNullOrWhiteSpace(eventItem.VenueType)
                        ? eventItem.Place
                        : eventItem.VenueType,
                    order.Id,
                    order.Quantity,
                    order.TotalPrice,
                    order.SelectedSeats);
            }
            catch (Exception ex)
            {
                message = "Заказ оформлен, но PDF-билет не отправился: " + ex.Message;
            }

            return Ok(new
            {
                Message = message,
                OrderId = order.Id,
                Quantity = order.Quantity,
                Event = eventItem.Title,
                Customer = customer.FullName,
                Price = order.TotalPrice,
                SelectedSeats = order.SelectedSeats
            });
        }

        [HttpPost("buySeats")]
        public async Task<IActionResult> BuySeats([FromBody] BuySeatsRequest request)
        {
            if (request.SeatIds == null || request.SeatIds.Count == 0)
                return BadRequest("Выберите места");

            var eventItem = await _context.Events.FindAsync(request.EventId);

            if (eventItem == null)
                return NotFound("Мероприятие не найдено");

            var seats = await _context.EventSeats
                .Where(s => request.SeatIds.Contains(s.Id) && s.EventId == request.EventId)
                .ToListAsync();

            if (seats.Count != request.SeatIds.Count)
                return BadRequest("Некоторые места не найдены");

            if (seats.Any(s => s.Status != "Свободно"))
                return BadRequest("Некоторые выбранные места уже заняты или заблокированы");

            if (seats.Count > eventItem.TotalTickets)
                return BadRequest($"Недостаточно билетов. Осталось только: {eventItem.TotalTickets}");

            var selectedSeatsText = string.Join("; ", seats
                .OrderBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .Select(s => $"Ряд {s.RowNumber}, место {s.SeatNumber}"));

            var customer = new Customer
            {
                FullName = request.FullName,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            int quantity = seats.Count;

            var order = new Order
            {
                CustomerId = customer.Id,
                EventId = eventItem.Id,
                OrderDate = DateTime.Now,
                Quantity = quantity,
                TotalPrice = eventItem.TicketPrice * quantity,
                SelectedSeats = selectedSeatsText,
                Status = "Оплачен"
            };

            _context.Orders.Add(order);

            eventItem.TotalTickets -= quantity;

            await _context.SaveChangesAsync();

            int index = 1;

            foreach (var seat in seats)
            {
                seat.Status = "Продано";

                var ticket = new Ticket
                {
                    EventId = eventItem.Id,
                    OrderId = order.Id,
                    TicketNumber = $"T-{DateTime.Now:yyyyMMddHHmmss}-{index}",
                    Status = $"Продан: ряд {seat.RowNumber}, место {seat.SeatNumber}",
                    Price = eventItem.TicketPrice
                };

                _context.Tickets.Add(ticket);

                index++;
            }

            await _context.SaveChangesAsync();

            string message = "Места успешно куплены. PDF-билет отправлен на указанную почту.";

            try
            {
                await _emailService.SendTicketEmail(
                    customer.Email,
                    customer.FullName,
                    eventItem.Title,
                    eventItem.EventDate,
                    string.IsNullOrWhiteSpace(eventItem.VenueType)
                        ? eventItem.Place
                        : eventItem.VenueType,
                    order.Id,
                    order.Quantity,
                    order.TotalPrice,
                    order.SelectedSeats);
            }
            catch (Exception ex)
            {
                message = "Заказ оформлен, но PDF-билет не отправился: " + ex.Message;
            }

            return Ok(new
            {
                Message = message,
                OrderId = order.Id,
                Quantity = order.Quantity,
                Event = eventItem.Title,
                Customer = customer.FullName,
                Price = order.TotalPrice,
                SelectedSeats = selectedSeatsText
            });
        }
    }

    public class BuyTicketRequest
    {
        public int EventId { get; set; }

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        public int Quantity { get; set; } = 1;
    }

    public class BuySeatsRequest
    {
        public int EventId { get; set; }

        public List<int> SeatIds { get; set; } = new();

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";
    }
}