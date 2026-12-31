using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    // Checkout and simulated payment. Only a logged-in customer gets here:
    // a guest is sent to the login page first, and comes back to the checkout after the login.
    [RequireRole(Roles.Customer)]
    public class CheckoutController : BaseController
    {
        // Test cards of the payment simulation. Any other valid 16-digit number is approved.
        private const string DeclinedCard = "4000000000000002";
        private const string NoFundsCard = "4000000000009995";

        private readonly CartService _cart;

        public CheckoutController(ShopDbContext db, CartService cart) : base(db)
        {
            _cart = cart;
        }

        // GET: /Checkout                           -> buys the whole cart
        // GET: /Checkout?productId=5&quantity=2    -> "Buy Now": buys one product, the cart is not touched
        [HttpGet]
        public IActionResult Index(int? productId, int quantity = 1)
        {
            CheckoutViewModel model = new CheckoutViewModel { ProductId = productId, Quantity = quantity };
            model.Lines = ReadLines(productId, quantity);

            IActionResult? rejected = RejectIfCannotBuy(model);
            if (rejected != null)
            {
                return rejected;
            }

            // A new identifier for every checkout page. It is sent back in a hidden field of the payment form.
            model.CheckoutId = Guid.NewGuid().ToString();
            model.ShownTotal = model.Total;

            // The name on a card is written in English letters only. A user name can have digits or Hebrew
            // letters (for example "fares8"), so it is written in the field only when it is made of English letters.
            string userName = HttpContext.Session.GetString("UserName") ?? "";
            model.CardHolder = userName.All(char.IsAsciiLetter) ? userName : "";

            return View(model);
        }

        // POST: /Checkout/Confirm   (the "Confirm Payment" button)
        [HttpPost]
        public IActionResult Confirm(CheckoutViewModel model)
        {
            int userId = CurrentUserId!.Value;

            // 1. The same confirmation again (double click, refresh, "back" and send again):
            //    the order already exists, so nothing is created and nothing is reduced.
            Order? existing = _db.Orders.FirstOrDefault(o => o.CheckoutId == model.CheckoutId && o.UserId == userId);
            if (existing != null)
            {
                TempData["Success"] = Text.T("This payment was already confirmed. Here is your order.");
                return RedirectToAction("Details", "Orders", new { id = existing.Id });
            }

            // 2. The products, the prices and the stock are read again from the database.
            //    Nothing that arrives from the browser is trusted, except the product id and the quantity.
            model.Lines = ReadLines(model.ProductId, model.Quantity);

            IActionResult? rejected = RejectIfCannotBuy(model);
            if (rejected != null)
            {
                return rejected;
            }

            // The hidden fields of the form (the checkout identifier, the total that was shown) are missing,
            // or were changed in the browser: a new checkout page is opened, with a message. Nothing is created.
            string[] paymentFields = { "CardNumber", "CardHolder", "ExpiryMonth", "ExpiryYear", "SecurityCode" };
            bool hiddenFieldsAreWrong = string.IsNullOrEmpty(model.CheckoutId)
                || ModelState.Any(field => field.Value!.Errors.Count > 0 && !paymentFields.Contains(field.Key));

            if (hiddenFieldsAreWrong)
            {
                TempData["Error"] = Text.T("The payment form was not sent correctly, so the checkout page was opened again. You were not charged.");
                return RedirectToAction("Index", new { productId = model.ProductId, quantity = model.Quantity });
            }

            // 3. Validation of the payment fields
            // Between two names there is one space, and there is no space before or after the name
            string cardHolder = model.CardHolder ?? "";

            if (cardHolder.Contains("  ") || cardHolder != cardHolder.Trim())
            {
                ModelState.AddModelError("CardHolder", "Write one space only between the names");
            }

            if (ModelState.IsValid && IsExpired(model.ExpiryMonth!.Value, model.ExpiryYear!.Value))
            {
                ModelState.AddModelError("ExpiryMonth", "This card has expired");
            }

            if (!ModelState.IsValid || string.IsNullOrEmpty(model.CheckoutId))
            {
                return ShowAgain(model);
            }

            // 4. A price or a discount changed after the page was shown: the customer sees the new total first
            if (model.Total != model.ShownTotal)
            {
                ViewBag.Notice = Text.T("A price changed while you were on this page. The total is now {0}. Please check it and confirm again.",
                                        Text.Price(model.Total));
                return ShowAgain(model);
            }

            // 5. Stock, payment and order: one database transaction. Everything succeeds, or nothing changes.
            using var transaction = _db.Database.BeginTransaction();

            try
            {
                foreach (CartLine line in model.Lines)
                {
                    // Conditional update: the stock is reduced only when there is still enough of it.
                    // The check and the reduction are one SQL command, so two customers cannot both get the last unit.
                    int changedRows = _db.Database.ExecuteSqlInterpolated(
                        $@"UPDATE Products
                           SET StockQuantity = StockQuantity - {line.Quantity}
                           WHERE Id = {line.Product.Id} AND StockQuantity >= {line.Quantity}
                             AND IsHidden = 0 AND IsRemoved = 0");

                    if (changedRows == 0)
                    {
                        // Another customer was faster. Everything that was reduced so far is returned.
                        transaction.Rollback();
                        TempData["Error"] = Text.T("Another customer has just bought {0}, and there is not enough stock left. You were not charged.",
                                                   line.Product.Name);
                        return BackToCartOrProduct(model);
                    }
                }

                // The simulated payment. A failed payment cancels the transaction, so the stock is not reduced.
                string? paymentError = SimulatePayment(model.CardNumber);
                if (paymentError != null)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", paymentError);
                    return ShowAgain(model);
                }

                Order order = new Order
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    Status = OrderStatus.Pending,
                    Total = model.Total,
                    CheckoutId = model.CheckoutId
                };

                foreach (CartLine line in model.Lines)
                {
                    order.Items.Add(new OrderItem
                    {
                        ProductId = line.Product.Id,
                        ProductName = line.Product.Name,
                        Quantity = line.Quantity,
                        OriginalPrice = line.Product.Price,
                        UnitPrice = line.Product.CurrentPrice
                    });
                }

                _db.Orders.Add(order);

                // The cart was bought, so it is emptied. "Buy Now" does not touch the cart.
                if (model.ProductId == null)
                {
                    Cart? cart = _cart.FindCart();
                    if (cart != null)
                    {
                        _db.CartItems.RemoveRange(cart.Items);
                    }
                }

                _db.SaveChanges();
                transaction.Commit();

                _cart.RefreshCartCount();
                TempData["Success"] = Text.T("Payment approved. Thank you for your order!");
                return RedirectToAction("Details", "Orders", new { id = order.Id });
            }
            catch (DbUpdateException)
            {
                // Two requests with the same checkout identifier arrived together (a fast double click).
                // The database accepted the first order and refused the second one, because CheckoutId is unique.
                transaction.Rollback();
                _db.ChangeTracker.Clear();

                Order? first = _db.Orders.FirstOrDefault(o => o.CheckoutId == model.CheckoutId && o.UserId == userId);
                if (first != null)
                {
                    return RedirectToAction("Details", "Orders", new { id = first.Id });
                }

                TempData["Error"] = Text.T("The order could not be saved. You were not charged. Please try again.");
                return BackToCartOrProduct(model);
            }
        }

        // ---------- Helpers ----------

        // What is being bought: one product ("Buy Now") or the lines of the cart
        private List<CartLine> ReadLines(int? productId, int quantity)
        {
            List<CartLine> lines = new List<CartLine>();

            if (productId != null)
            {
                Product? product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == productId);
                lines.Add(new CartLine
                {
                    Product = product ?? new Product { Name = "This product", IsRemoved = true },
                    Quantity = quantity,
                    Problem = _cart.FindProblem(product, quantity)
                });
            }
            else
            {
                Cart? cart = _cart.FindCart();
                if (cart != null)
                {
                    foreach (CartItem item in cart.Items.OrderBy(i => i.Id))
                    {
                        lines.Add(new CartLine
                        {
                            Product = item.Product!,
                            Quantity = item.Quantity,
                            Problem = _cart.FindProblem(item.Product, item.Quantity)
                        });
                    }
                }
            }

            return lines;
        }

        // The checkout is rejected when the cart is empty, a product is not available,
        // or a quantity is higher than the stock. The customer gets the reason.
        private IActionResult? RejectIfCannotBuy(CheckoutViewModel model)
        {
            if (model.Lines.Count == 0)
            {
                TempData["Error"] = Text.T("Your cart is empty, so there is nothing to pay for.");
                return RedirectToAction("Index", "Cart");
            }

            List<string> problems = model.Lines.Where(l => l.Problem != null).Select(l => l.Problem!).ToList();
            if (problems.Count > 0)
            {
                TempData["Error"] = Text.T("Checkout was not possible.") + " " + string.Join(" ", problems);
                return BackToCartOrProduct(model);
            }

            return null;
        }

        private IActionResult BackToCartOrProduct(CheckoutViewModel model)
        {
            if (model.ProductId == null)
            {
                return RedirectToAction("Index", "Cart");
            }

            bool productCanBeSeen = _db.VisibleProducts.Any(p => p.Id == model.ProductId);
            if (productCanBeSeen)
            {
                return RedirectToAction("Details", "Products", new { id = model.ProductId });
            }
            return RedirectToAction("Index", "Products");
        }

        // The checkout page again, with the error messages.
        // The view never writes the card number and the security code back: the customer types them again.
        private IActionResult ShowAgain(CheckoutViewModel model)
        {
            model.ShownTotal = model.Total;
            return View("Index", model);
        }

        // True when the last day of the expiry month already passed
        private static bool IsExpired(int month, int year)
        {
            DateTime firstDayAfter = new DateTime(year, month, 1).AddMonths(1);
            return firstDayAfter <= DateTime.Today;
        }

        // The predictable payment simulation. Returns null when the payment is approved, or the reason of the failure.
        private static string? SimulatePayment(string cardNumber)
        {
            string digits = cardNumber.Replace(" ", "");

            if (digits == DeclinedCard)
            {
                return "Payment failed: the card was declined. No order was created and the stock was not changed.";
            }

            if (digits == NoFundsCard)
            {
                return "Payment failed: not enough funds on the card. No order was created and the stock was not changed.";
            }

            return null;
        }
    }
}
