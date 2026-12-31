using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Services
{
    // Finds the shopping cart of the current visitor. The carts are saved in the database.
    //   Customer: the cart is found by the user's Id, so it is still there after logging out and in again.
    //   Guest:    the Id of the cart is kept in the session.
    public class CartService
    {
        private readonly ShopDbContext _db;
        private readonly ISession _session;
        private readonly SiteText _text;

        public CartService(ShopDbContext db, IHttpContextAccessor accessor, SiteText text)
        {
            _db = db;
            _text = text;
            _session = accessor.HttpContext!.Session;
        }

        // The cart with its products, or null when the visitor has no cart yet
        public Cart? FindCart()
        {
            int? userId = _session.GetInt32("UserId");
            int? guestCartId = _session.GetInt32("CartId");

            IQueryable<Cart> carts = _db.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .ThenInclude(p => p!.Category);

            if (userId != null)
            {
                return carts.FirstOrDefault(c => c.UserId == userId);
            }

            if (guestCartId != null)
            {
                return carts.FirstOrDefault(c => c.Id == guestCartId && c.UserId == null);
            }

            return null;
        }

        // The cart of the visitor. A new empty cart is created when there is none.
        public Cart GetOrCreateCart()
        {
            Cart? cart = FindCart();

            if (cart == null)
            {
                cart = new Cart { UserId = _session.GetInt32("UserId") };
                _db.Carts.Add(cart);
                _db.SaveChanges();

                if (cart.UserId == null)
                {
                    _session.SetInt32("CartId", cart.Id);
                }
            }

            return cart;
        }

        // The number next to "Cart" in the menu. It is saved in the session after every change of the cart.
        public void RefreshCartCount()
        {
            Cart? cart = FindCart();
            int count = cart == null ? 0 : cart.Items.Sum(i => i.Quantity);
            _session.SetInt32("CartCount", count);
        }

        // Called after a login: the products the guest chose are added to the customer's own cart
        public void MoveGuestCartToCustomer(int? guestCartId, int userId)
        {
            Cart? guestCart = _db.Carts
                .Include(c => c.Items)
                .FirstOrDefault(c => c.Id == guestCartId && c.UserId == null);

            if (guestCart != null)
            {
                Cart customerCart = GetOrCreateCart();

                foreach (CartItem guestItem in guestCart.Items)
                {
                    CartItem? sameProduct = customerCart.Items.FirstOrDefault(i => i.ProductId == guestItem.ProductId);

                    if (sameProduct == null)
                    {
                        customerCart.Items.Add(new CartItem { ProductId = guestItem.ProductId, Quantity = guestItem.Quantity });
                    }
                    else
                    {
                        sameProduct.Quantity += guestItem.Quantity;
                    }
                }

                _db.Carts.Remove(guestCart);
                _db.SaveChanges();
            }

            RefreshCartCount();
        }

        // Can this quantity of the product be bought right now?
        // Returns null when it can, or a sentence that explains why not.
        // The cart page and the checkout use the same check.
        public string? FindProblem(Product? product, int quantity)
        {
            if (product == null || product.IsHidden || product.IsRemoved)
            {
                return product == null
                    ? _text.T("This product is no longer available in the shop.")
                    : _text.T("{0} is no longer available in the shop.", product.Name);
            }

            if (quantity < 1)
            {
                return _text.T("The quantity of {0} must be at least 1.", product.Name);
            }

            if (product.StockQuantity == 0)
            {
                return _text.T("{0} is out of stock.", product.Name);
            }

            if (quantity > product.StockQuantity)
            {
                return product.StockQuantity == 1
                    ? _text.T("Only 1 unit of {0} left in stock, and you asked for {1}.", product.Name, quantity)
                    : _text.T("Only {0} units of {1} left in stock, and you asked for {2}.", product.StockQuantity, product.Name, quantity);
            }

            return null;
        }
    }
}
