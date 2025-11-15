namespace ABCRetailers.Models
{
    public class OrderCreateRequest
    {
        public string CustomerId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime? OrderDate { get; set; }
    }

    public class OrderUpdateRequest
    {
        public string? CustomerId { get; set; }
        public string? ProductId { get; set; }
        public int? Quantity { get; set; }
        public string? Status { get; set; }
    }
}