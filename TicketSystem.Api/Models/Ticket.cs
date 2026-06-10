namespace TicketSystem.Api.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int? OrderId { get; set; }
        public string TicketNumber { get; set; } = "";
        public string Status { get; set; } = "";
        public decimal Price { get; set; }
    }
}