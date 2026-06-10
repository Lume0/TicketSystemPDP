namespace TicketSystem.Api.Models

{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int EventId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public int Quantity { get; set; }

        public string? SelectedSeats { get; set; }

        public string Status { get; set; }

        public Customer Customer { get; set; }

        public Event Event { get; set; }
    }
}