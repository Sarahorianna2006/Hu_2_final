namespace MyNamespace.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public int ClientId { get; set; }
        public int TicketId { get; set; }
        public DateOnly PurchaseDate { get; set; }
        public int Quantity { get; set; }
    }
}