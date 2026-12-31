namespace OnlineShop.Models
{
    // A shopping cart. A customer's cart is found by UserId.
    // A guest's cart has no user: its Id is kept in the guest's session.
    public class Cart
    {
        public int Id { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }

    // One product in a cart
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }
    }
}
