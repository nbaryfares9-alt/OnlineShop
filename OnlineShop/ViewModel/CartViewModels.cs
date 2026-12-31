using OnlineShop.Models;

namespace OnlineShop.ViewModel
{
    // One row of the cart page and of the checkout page
    public class CartLine
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }

        // Null when the line can be bought. Otherwise the reason, for example "Only 1 unit left in stock".
        public string? Problem { get; set; }

        public decimal OriginalTotal
        {
            get { return Product.Price * Quantity; }
        }

        public decimal Total
        {
            get { return Product.CurrentPrice * Quantity; }
        }
    }

    public class CartViewModel
    {
        public List<CartLine> Lines { get; set; } = new List<CartLine>();

        // Sum of the prices before discounts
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

        public bool HasProblems
        {
            get { return Lines.Any(l => l.Problem != null); }
        }
    }
}
