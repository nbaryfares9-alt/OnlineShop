using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models
{
    // A registered user: the administrator or a customer
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string FullName { get; set; } = "";

        [Required, StringLength(100)]
        public string Email { get; set; } = "";

        // The password itself is never saved, only its hash
        [Required]
        public string PasswordHash { get; set; } = "";

        // The role of the user: a row of the Roles table
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public DateTime RegisteredAt { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
