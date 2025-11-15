namespace ABCRetailers.Models
{
    public class Order
    {
        public string OrderId { get; set; } = Guid.NewGuid().ToString();
        public string CustomerId { get; set; } = string.Empty;
        public int ProductId { get; set; } // Keep as int
        public string ProductName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty; // Added missing property
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Changed from double to decimal
        public decimal TotalPrice { get; set; } // Changed from double to decimal
        public string ShippingAddress { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}