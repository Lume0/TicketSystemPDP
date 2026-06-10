namespace TicketSystem.Web.Models
{
    public class BuySeatsModel
    {
        public int EventId { get; set; }

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        public List<int> SeatIds { get; set; } = new();

        public EventModel? Event { get; set; }

        public List<EventSeatModel> Seats { get; set; } = new();
    }
}