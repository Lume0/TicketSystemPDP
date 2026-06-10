using Microsoft.AspNetCore.Mvc;
using TicketSystem.Web.Models;
using TicketSystem.Web.Services;

namespace TicketSystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController()
        {
            _apiService = new ApiService();
        }

        public async Task<IActionResult> Index()
        {
            var events = await _apiService.GetEvents();
            return View(events);
        }

        public async Task<IActionResult> Menu()
        {
            var events = await _apiService.GetEvents();
            return View(events);
        }

        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _apiService.GetEvent(id);

            if (eventItem == null)
                return NotFound();

            return View(eventItem);
        }

        public async Task<IActionResult> Buy(int id)
        {
            var eventItem = await _apiService.GetEvent(id);

            if (eventItem == null)
                return NotFound();

            if (eventItem.VenueType == "Концертный зал")
                return RedirectToAction("Seats", new { id = eventItem.Id });

            var model = new BuyTicketModel
            {
                EventId = eventItem.Id,
                Quantity = 1,
                Event = eventItem
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Buy(BuyTicketModel model)
        {
            if (model.Quantity <= 0)
            {
                ViewBag.Error = "Количество билетов должно быть больше 0";
                model.Event = await _apiService.GetEvent(model.EventId);
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.FullName) ||
                string.IsNullOrWhiteSpace(model.Phone) ||
                string.IsNullOrWhiteSpace(model.Email))
            {
                ViewBag.Error = "Заполните все поля";
                model.Event = await _apiService.GetEvent(model.EventId);
                return View(model);
            }

            var eventItem = await _apiService.GetEvent(model.EventId);

            if (eventItem == null)
                return NotFound();

            var paymentModel = new PaymentModel
            {
                PaymentType = "Quantity",
                EventId = model.EventId,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Quantity = model.Quantity,
                EventTitle = eventItem.Title,
                TotalPrice = eventItem.TicketPrice * model.Quantity
            };

            return View("Payment", paymentModel);
        }

        public async Task<IActionResult> Seats(int id)
        {
            var eventItem = await _apiService.GetEvent(id);

            if (eventItem == null)
                return NotFound();

            var seats = await _apiService.GetSeatsByEvent(id);

            var model = new BuySeatsModel
            {
                EventId = id,
                Event = eventItem,
                Seats = seats
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Seats(BuySeatsModel model)
        {
            if (model.SeatIds == null || model.SeatIds.Count == 0)
            {
                ViewBag.Error = "Выберите хотя бы одно место";
                model.Event = await _apiService.GetEvent(model.EventId);
                model.Seats = await _apiService.GetSeatsByEvent(model.EventId);
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.FullName) ||
                string.IsNullOrWhiteSpace(model.Phone) ||
                string.IsNullOrWhiteSpace(model.Email))
            {
                ViewBag.Error = "Заполните все поля";
                model.Event = await _apiService.GetEvent(model.EventId);
                model.Seats = await _apiService.GetSeatsByEvent(model.EventId);
                return View(model);
            }

            var eventItem = await _apiService.GetEvent(model.EventId);
            var seats = await _apiService.GetSeatsByEvent(model.EventId);

            if (eventItem == null)
                return NotFound();

            var selectedSeats = seats
                .Where(s => model.SeatIds.Contains(s.Id))
                .OrderBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .ToList();

            var selectedSeatsText = string.Join("; ", selectedSeats
                .Select(s => $"Ряд {s.RowNumber}, место {s.SeatNumber}"));

            var paymentModel = new PaymentModel
            {
                PaymentType = "Seats",
                EventId = model.EventId,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Quantity = model.SeatIds.Count,
                SeatIds = model.SeatIds,
                SelectedSeatsText = selectedSeatsText,
                EventTitle = eventItem.Title,
                TotalPrice = eventItem.TicketPrice * model.SeatIds.Count
            };

            return View("Payment", paymentModel);
        }

        [HttpPost]
        public async Task<IActionResult> CompletePayment(PaymentModel model)
        {
            if (model.PaymentType == "Seats")
            {
                var buySeatsModel = new BuySeatsModel
                {
                    EventId = model.EventId,
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Email = model.Email,
                    SeatIds = model.SeatIds
                };

                var result = await _apiService.BuySeats(buySeatsModel);

                if (result == null)
                {
                    ViewBag.Error = _apiService.LastError;
                    return View("Payment", model);
                }

                return View("Success", result);
            }
            else
            {
                var buyTicketModel = new BuyTicketModel
                {
                    EventId = model.EventId,
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Email = model.Email,
                    Quantity = model.Quantity
                };

                var result = await _apiService.BuyTicket(buyTicketModel);

                if (result == null)
                {
                    ViewBag.Error = _apiService.LastError;
                    return View("Payment", model);
                }

                return View("Success", result);
            }
        }
    }
}