using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;

namespace OnlineShop.Controllers
{
    // The administrator sees the registered customers and the order history of each one
    [RequireRole(Roles.Admin)]
    public class AdminCustomersController : BaseController
    {
        public AdminCustomersController(ShopDbContext db) : base(db)
        {
        }

        // GET: /AdminCustomers
        [HttpGet]
        public IActionResult Index()
        {
            List<User> customers = _db.Users
                .Include(u => u.Orders)
                .Where(u => u.Role!.Name == Roles.Customer)
                .OrderBy(u => u.FullName)
                .ToList();

            return View(customers);
        }

        // GET: /AdminCustomers/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            User? customer = _db.Users
                .Include(u => u.Orders)
                .ThenInclude(o => o.Items)
                .FirstOrDefault(u => u.Id == id && u.Role!.Name == Roles.Customer);

            if (customer == null)
            {
                return NotFoundPage(Text.T("This customer does not exist."));
            }

            return View(customer);
        }
    }
}
