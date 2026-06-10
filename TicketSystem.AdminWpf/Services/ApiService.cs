using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using TicketSystem.AdminWpf.Models;

namespace TicketSystem.AdminWpf.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        private const string BaseUrl = "https://localhost:7037/api/";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<LoginResponse?> Login(string login, string password)
        {
            var request = new
            {
                Login = login,
                Password = password
            };

            var json = JsonConvert.SerializeObject(request);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "Auth/login",
                content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<LoginResponse>(responseJson);
        }

        public async Task<List<EventModel>> GetEvents()
        {
            var response = await _httpClient.GetAsync(BaseUrl + "Events");

            if (!response.IsSuccessStatusCode)
                return new List<EventModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<EventModel>>(json)
                   ?? new List<EventModel>();
        }

        public async Task<bool> AddEvent(EventModel eventModel)
        {
            var json = JsonConvert.SerializeObject(eventModel);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "Events",
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEvent(EventModel eventModel)
        {
            var json = JsonConvert.SerializeObject(eventModel);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PutAsync(
                BaseUrl + "Events/" + eventModel.Id,
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEvent(int id)
        {
            var response = await _httpClient.DeleteAsync(
                BaseUrl + "Events/" + id);

            return response.IsSuccessStatusCode;
        }

        public async Task<List<OrderModel>> GetOrders()
        {
            var response = await _httpClient.GetAsync(
                BaseUrl + "Orders");

            if (!response.IsSuccessStatusCode)
                return new List<OrderModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<OrderModel>>(json)
                   ?? new List<OrderModel>();
        }

        public async Task<DashboardModel> GetDashboard()
        {
            var events = await GetEvents();
            var orders = await GetOrders();

            return new DashboardModel
            {
                EventsCount = events.Count,
                OrdersCount = orders.Count,
                TotalRevenue = orders.Sum(o => o.TotalPrice)
            };
        }

        public async Task<List<EventSeatModel>> GetSeatsByEvent(int eventId)
        {
            var response = await _httpClient.GetAsync(
                BaseUrl + "EventSeats/event/" + eventId);

            if (!response.IsSuccessStatusCode)
                return new List<EventSeatModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<EventSeatModel>>(json)
                   ?? new List<EventSeatModel>();
        }

        public async Task<bool> BlockSeat(int seatId)
        {
            var response = await _httpClient.PostAsync(
                BaseUrl + "EventSeats/block/" + seatId,
                null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UnblockSeat(int seatId)
        {
            var response = await _httpClient.PostAsync(
                BaseUrl + "EventSeats/unblock/" + seatId,
                null);

            return response.IsSuccessStatusCode;
        }
        public async Task<bool> BlockSeats(List<int> seatIds)
        {
            var json = JsonConvert.SerializeObject(new
            {
                SeatIds = seatIds
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "EventSeats/blockMany",
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UnblockSeats(List<int> seatIds)
        {
            var json = JsonConvert.SerializeObject(new
            {
                SeatIds = seatIds
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "EventSeats/unblockMany",
                content);

            return response.IsSuccessStatusCode;
        }
    }
}