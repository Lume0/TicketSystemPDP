namespace TicketSystem.Web.Models
{
    public class OrderResultModel
    {
        public string Message { get; set; } = "";

        public int OrderId { get; set; }

        public int Quantity { get; set; }

        public string Event { get; set; } = "";

        public string Customer { get; set; } = "";

        public decimal Price { get; set; }

        public string? SelectedSeats { get; set; }
    }
}