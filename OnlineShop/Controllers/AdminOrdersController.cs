using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;

namespace OnlineShop.Controllers
{
    // The administrator sees all the orders and updates their status
    [RequireRole(Roles.Admin)]
    public class AdminOrdersController : BaseController
    {
        public AdminOrdersController(ShopDbContext db) : base(db)
        {
        }

        // GET: /AdminOrders
        [HttpGet]
        public IActionResult Index()
        {
            List<Order> orders = _db.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        // GET: /AdminOrders/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            Order? order = _db.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFoundPage(Text.T("This order does not exist."));
            }

            return View(order);
        }

        // POST: /AdminOrders/UpdateStatus
        [HttpPost]
        public IActionResult UpdateStatus(int id, string? status)
        {
            Order? order = _db.Orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFoundPage(Text.T("This order does not exist."));
            }

            // Only the four names of the statuses are accepted: Pending, Processing, Shipped, Delivered.
            // A number ("2") or two names together ("Shipped,Delivered") are not in the list, so they are refused.
            if (Enum.GetNames<OrderStatus>().Contains(status) && Enum.TryParse(status, out OrderStatus newStatus))
            {
                order.Status = newStatus;
                _db.SaveChanges();
                TempData["Success"] = Text.T("Order #{0} is now {1}.", order.Id, Text.T(newStatus.ToString()));
            }
            else
            {
                TempData["Error"] = Text.T("This is not a valid order status.");
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
