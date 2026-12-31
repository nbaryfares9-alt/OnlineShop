namespace OnlineShop.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered
    }

    // An order is created only after a successful (simulated) payment
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; }

        public decimal Total { get; set; }

        // The unique identifier of the checkout page that created this order.
        // The database does not allow two orders with the same value (see ShopDbContext).
        public string CheckoutId { get; set; } = "";

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    // One product in an order. The name and the prices are copied at the moment of the purchase,
    // so the order stays the same when the product is edited or removed later.
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string ProductName { get; set; } = "";

        public int Quantity { get; set; }

        // Price before the discount, and the price that was paid
        public decimal OriginalPrice { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
