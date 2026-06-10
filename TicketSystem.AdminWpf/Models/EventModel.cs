namespace TicketSystem.AdminWpf.Models
{
    public class EventModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime EventDate { get; set; }

        public string Place { get; set; } = "";

        public decimal TicketPrice { get; set; }

        public int TotalTickets { get; set; }

        public string? PosterImage { get; set; }

        public string? VenueType { get; set; }
    }
}