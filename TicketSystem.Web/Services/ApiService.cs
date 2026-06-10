using Newtonsoft.Json;
using System.Text;
using TicketSystem.Web.Models;

namespace TicketSystem.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public string LastError { get; private set; } = "";

        private const string BaseUrl = "https://localhost:7037/api/";

        public ApiService()
        {
            _httpClient = new HttpClient();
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

        public async Task<EventModel?> GetEvent(int id)
        {
            var response = await _httpClient.GetAsync(BaseUrl + "Events/" + id);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<EventModel>(json);
        }

        public async Task<List<EventSeatModel>> GetSeatsByEvent(int eventId)
        {
            var response = await _httpClient.GetAsync(BaseUrl + "EventSeats/event/" + eventId);

            if (!response.IsSuccessStatusCode)
                return new List<EventSeatModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<EventSeatModel>>(json)
                   ?? new List<EventSeatModel>();
        }

        public async Task<OrderResultModel?> BuyTicket(BuyTicketModel model)
        {
            LastError = "";

            var request = new
            {
                EventId = model.EventId,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Quantity = model.Quantity
            };

            var json = JsonConvert.SerializeObject(request);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(BaseUrl + "Orders/buy", content);

            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                LastError = responseJson;
                return null;
            }

            return JsonConvert.DeserializeObject<OrderResultModel>(responseJson);
        }

        public async Task<OrderResultModel?> BuySeats(BuySeatsModel model)
        {
            LastError = "";

            var request = new
            {
                EventId = model.EventId,
                SeatIds = model.SeatIds,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email
            };

            var json = JsonConvert.SerializeObject(request);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(BaseUrl + "Orders/buySeats", content);

            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                LastError = responseJson;
                return null;
            }

            return JsonConvert.DeserializeObject<OrderResultModel>(responseJson);
        }
    }
}