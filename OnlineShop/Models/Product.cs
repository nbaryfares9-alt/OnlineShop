using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = "";

        [Required, StringLength(600)]
        public string Description { get; set; } = "";

        // Address of the picture, for example /images/products/sony-wh-1000xm5.jpg
        [Required]
        public string ImageUrl { get; set; } = "";

        // More pictures of the same product, shown on the product page
        public List<ProductImage> MoreImages { get; set; } = new List<ProductImage>();

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        // Never negative. The database also checks it (see ShopDbContext).
        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        // Simple text, for example "RAM: 16 GB; Storage: 512 GB SSD". The AI assistant answers from it.
        [Required, StringLength(600)]
        public string Specifications { get; set; } = "";

        // Hidden: the administrator took the product off the shop for now.
        // Removed: the product was deleted from the shop. The row stays, so previous orders are preserved.
        public bool IsHidden { get; set; }
        public bool IsRemoved { get; set; }

        // Discount (optional). It is active only between the two dates.
        public decimal? DiscountPrice { get; set; }
        public DateTime? DiscountStart { get; set; }
        public DateTime? DiscountEnd { get; set; }

        // ---------- Calculated values (not columns in the database) ----------

        [NotMapped]
        public bool HasActiveDiscount
        {
            get
            {
                DateTime today = DateTime.Today;
                return DiscountPrice != null && DiscountStart <= today && DiscountEnd >= today;
            }
        }

        // The price the customer pays right now
        [NotMapped]
        public decimal CurrentPrice
        {
            get { return HasActiveDiscount ? DiscountPrice!.Value : Price; }
        }

        [NotMapped]
        public int DiscountPercent
        {
            get { return (int)Math.Round((Price - CurrentPrice) / Price * 100); }
        }

        [NotMapped]
        public bool IsInStock
        {
            get { return StockQuantity > 0; }
        }

        // How many times a search in the catalog found this product.
        // The home page shows the product with the highest number as "Most searched".
        public int SearchCount { get; set; }

        // Popularity: units sold in all orders. Filled by the controller when it is needed.
        [NotMapped]
        public int SoldCount { get; set; }

        // Splits the specifications text into lines: "RAM: 16 GB; Storage: 512 GB" -> two lines
        public List<string> GetSpecificationLines()
        {
            List<string> lines = new List<string>();

            foreach (string part in Specifications.Split(';'))
            {
                if (part.Trim().Length > 0)
                {
                    lines.Add(part.Trim());
                }
            }

            return lines;
        }
    }
}
