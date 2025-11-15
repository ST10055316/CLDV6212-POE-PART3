using Microsoft.AspNetCore.Identity;

namespace ABCRetailers.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ShippingAddress { get; set; }
    }
}