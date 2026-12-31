using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models
{
    // The names of the two roles of the shop. The code compares with these names.
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    // A role of a user. The table has two rows: Admin and Customer.
    public class Role
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; } = "";

        public List<User> Users { get; set; } = new List<User>();
    }
}
