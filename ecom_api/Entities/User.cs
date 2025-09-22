using System.ComponentModel.DataAnnotations;

namespace ecom_api.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Customer"; // Admin, Seller, Customer
    }
}
