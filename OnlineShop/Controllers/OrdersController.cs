using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;

namespace OnlineShop.Controllers
{
    // The order history of the logged-in customer
    [RequireRole(Roles.Customer)]
    public class OrdersController : BaseController
    {
        public OrdersController(ShopDbContext db) : base(db)
        {
        }

        // GET: /Orders
        [HttpGet]
        public IActionResult Index()
        {
            // Only the orders of the customer who is logged in
            List<Order> orders = _db.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == CurrentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        // GET: /Orders/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            Order? order = _db.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFoundPage(Text.T("This order does not exist."));
            }

            // An order of another customer: status code 403, even when the address was typed by hand
            if (order.UserId != CurrentUserId)
            {
                return AccessDeniedPage();
            }

            return View(order);
        }
    }
}
