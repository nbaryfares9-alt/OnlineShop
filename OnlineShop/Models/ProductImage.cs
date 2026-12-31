using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models
{
    // One more picture of a product. The first picture is Product.ImageUrl;
    // the product page shows it together with these pictures and lets the customer move between them.
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // Address of the picture, for example /images/products/sony-wh-1000xm5-2.jpg
        [Required]
        public string ImageUrl { get; set; } = "";
    }
}
