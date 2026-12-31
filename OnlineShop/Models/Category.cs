using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(40, ErrorMessage = "Category name can have up to 40 characters")]
        public string Name { get; set; } = "";

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
