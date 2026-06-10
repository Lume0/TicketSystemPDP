namespace TicketSystem.Api.Models
{
    public class EventSeat
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        public int RowNumber { get; set; }

        public int SeatNumber { get; set; }

        public string Sector { get; set; } = "";

        public string Status { get; set; } = "Свободно";

        public Event Event { get; set; }
    }
}