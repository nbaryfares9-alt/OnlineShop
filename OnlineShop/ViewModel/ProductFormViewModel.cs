using System.ComponentModel.DataAnnotations;
using OnlineShop.Models;

namespace OnlineShop.ViewModel
{
    // The administrator's form for adding and editing a product
    public class ProductFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must have 2 to 80 characters")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Description is required")]
        [StringLength(600, MinimumLength = 10, ErrorMessage = "Description must have 10 to 600 characters")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Choose a category")]
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100,000")]
        [Display(Name = "Price")]
        public decimal? Price { get; set; }

        // The currency of the two prices that were typed in the form: "USD" or "ILS".
        // The database keeps every price in dollars, so a price in shekels is converted when the product is saved.
        [Display(Name = "Currency")]
        public string PriceCurrency { get; set; } = "USD";

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, 100000, ErrorMessage = "Stock quantity must be between 0 and 100,000. It cannot be negative.")]
        [Display(Name = "Stock quantity")]
        public int? StockQuantity { get; set; }

        [Required(ErrorMessage = "Specifications are required: the AI assistant answers from them")]
        [StringLength(600, ErrorMessage = "Specifications can have up to 600 characters")]
        public string Specifications { get; set; } = "";

        [Display(Name = "Hidden (not shown in the shop)")]
        public bool IsHidden { get; set; }

        // The picture file that was chosen. Required for a new product, optional when editing.
        [Display(Name = "Picture")]
        public IFormFile? ImageFile { get; set; }

        // The picture the product has now (shown in the edit form)
        public string? CurrentImageUrl { get; set; }

        // ---------- Discount: a product has a discount when the discount price is filled ----------

        [Range(0.01, 100000, ErrorMessage = "Discount price must be between 0.01 and 100,000")]
        [Display(Name = "Discount price")]
        public decimal? DiscountPrice { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "First day")]
        public DateTime? DiscountStart { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Last day")]
        public DateTime? DiscountEnd { get; set; }

        // For the drop-down list of the form
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}
