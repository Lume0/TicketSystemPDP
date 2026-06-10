namespace TicketSystem.Web.Models
{
    public class BuyTicketModel
    {
        public int EventId { get; set; }

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        public int Quantity { get; set; } = 1;

        public EventModel? Event { get; set; }
    }
}