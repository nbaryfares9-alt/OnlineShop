using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    // The shopping cart. Guests and customers have a cart. The administrator does not buy.
    public class CartController : BaseController
    {
        private readonly CartService _cart;

        public CartController(ShopDbContext db, CartService cart) : base(db)
        {
            _cart = cart;
        }

        // Runs before every action of this controller
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (CurrentRole == Roles.Admin)
            {
                context.Result = AccessDeniedPage();
            }
        }

        // GET: /Cart
        [HttpGet]
        public IActionResult Index()
        {
            CartViewModel model = new CartViewModel();
            Cart? cart = _cart.FindCart();

            if (cart != null)
            {
                // The prices and the stock are read from the database every time the page is shown.
                // When another customer bought the product in the meantime, the line explains the problem.
                foreach (CartItem item in cart.Items.OrderBy(i => i.Id))
                {
                    model.Lines.Add(new CartLine
                    {
                        Product = item.Product!,
                        Quantity = item.Quantity,
                        Problem = _cart.FindProblem(item.Product, item.Quantity)
                    });
                }
            }

            _cart.RefreshCartCount();
            return View(model);
        }

        // POST: /Cart/Add
        [HttpPost]
        public IActionResult Add(int productId, int quantity = 1, string? returnUrl = null)
        {
            Product? product = _db.VisibleProducts.FirstOrDefault(p => p.Id == productId);

            if (product == null)
            {
                return NotFoundPage(Text.T("The product you tried to add does not exist in the shop."));
            }

            Cart cart = _cart.GetOrCreateCart();
            CartItem? item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            // The quantity that is already in the cart counts too
            int newQuantity = quantity + (item == null ? 0 : item.Quantity);
            string? problem = _cart.FindProblem(product, newQuantity);

            if (quantity < 1)
            {
                problem = Text.T("The quantity must be at least 1.");
            }
            else if (problem != null && item != null)
            {
                problem += " " + Text.T("You already have {0} in your cart.", item.Quantity);
            }

            if (problem != null)
            {
                TempData["Error"] = problem;
            }
            else
            {
                if (item == null)
                {
                    cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
                }
                else
                {
                    item.Quantity = newQuantity;
                }

                _db.SaveChanges();
                _cart.RefreshCartCount();
                TempData["Success"] = Text.T("{0} was added to your cart.", product.Name);
            }

            // Back to the page the customer was on (only a page of this site)
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl!);
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Update   (changes the quantity of one product)
        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            Cart? cart = _cart.FindCart();
            CartItem? item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
            {
                TempData["Error"] = Text.T("This product is not in your cart.");
                return RedirectToAction("Index");
            }

            string? problem = _cart.FindProblem(item.Product, quantity);

            if (problem != null)
            {
                TempData["Error"] = problem + " " + Text.T("The quantity was not changed.");
            }
            else
            {
                item.Quantity = quantity;
                _db.SaveChanges();
                TempData["Success"] = Text.T("The quantity of {0} was updated.", item.Product!.Name);
            }

            _cart.RefreshCartCount();
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            Cart? cart = _cart.FindCart();
            CartItem? item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                string name = item.Product!.Name;
                _db.CartItems.Remove(item);
                _db.SaveChanges();
                TempData["Success"] = Text.T("{0} was removed from your cart.", name);
            }
            else
            {
                // For example: the product was already removed in another tab of the browser
                TempData["Error"] = Text.T("This product is not in your cart.");
            }

            _cart.RefreshCartCount();
            return RedirectToAction("Index");
        }
    }
}
