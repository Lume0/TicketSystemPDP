namespace TicketSystem.Web.Models
{
    public class PaymentModel
    {
        public string PaymentType { get; set; } = "";

        public int EventId { get; set; }

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        public int Quantity { get; set; }

        public List<int> SeatIds { get; set; } = new();

        public string? SelectedSeatsText { get; set; }

        public string EventTitle { get; set; } = "";

        public decimal TotalPrice { get; set; }
    }
}