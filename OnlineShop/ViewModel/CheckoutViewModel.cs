using System.ComponentModel.DataAnnotations;

namespace OnlineShop.ViewModel
{
    // The checkout page: what is being bought, and the payment form
    public class CheckoutViewModel
    {
        // ---------- What is being bought (always read again from the database) ----------

        public List<CartLine> Lines { get; set; } = new List<CartLine>();

        public decimal Subtotal
        {
            get { return Lines.Sum(l => l.OriginalTotal); }
        }

        public decimal Discount
        {
            get { return Subtotal - Total; }
        }

        public decimal Total
        {
            get { return Lines.Sum(l => l.Total); }
        }

        // ---------- Hidden fields of the form ----------

        // "Buy Now": the product and the quantity. Empty when the whole cart is bought.
        public int? ProductId { get; set; }
        public int Quantity { get; set; } = 1;

        // The unique identifier of this checkout. One identifier can create one order only.
        public string CheckoutId { get; set; } = "";

        // The total the customer saw on the page. The server compares it with the total it calculates.
        public decimal ShownTotal { get; set; }

        // ---------- Payment fields (simulation). They are checked and never saved. ----------

        [Required(ErrorMessage = "Name on the card is required")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Name on the card must have 2 to 60 characters")]
        [RegularExpression(@"^[A-Za-z '.\-]+$", ErrorMessage = "Name on the card can have English letters only")]
        [Display(Name = "Name on the card")]
        public string CardHolder { get; set; } = "";

        [Required(ErrorMessage = "Card number is required")]
        [RegularExpression(@"^(\d{4} ?){3}\d{4}$", ErrorMessage = "Card number must have 16 digits")]
        [Display(Name = "Card number")]
        public string CardNumber { get; set; } = "";

        // The expiry date is chosen from two lists, so a date that does not exist cannot be typed
        [Required(ErrorMessage = "Choose the expiry month")]
        [Range(1, 12, ErrorMessage = "Choose the expiry month")]
        [Display(Name = "Expiry month")]
        public int? ExpiryMonth { get; set; }

        [Required(ErrorMessage = "Choose the expiry year")]
        [Range(2000, LastExpiryYear, ErrorMessage = "Choose the expiry year")]
        [Display(Name = "Expiry year")]
        public int? ExpiryYear { get; set; }

        // The last year in the list of the expiry years
        public const int LastExpiryYear = 2050;

        [Required(ErrorMessage = "Security code is required")]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "Security code must have 3 digits")]
        [Display(Name = "Security code (CVV)")]
        public string SecurityCode { get; set; } = "";
    }
}
