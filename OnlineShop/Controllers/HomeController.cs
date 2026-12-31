using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(ShopDbContext db) : base(db)
        {
        }

        // GET: /
        [HttpGet]
        public IActionResult Index()
        {
            HomeViewModel model = new HomeViewModel();

            // Counted in the database, so the number changes when a product is added, hidden or removed
            model.ProductCount = _db.VisibleProducts.Count();

            model.Categories = _db.Categories
                .Include(c => c.Products.Where(p => !p.IsHidden && !p.IsRemoved))
                .OrderBy(c => c.Name)
                .ToList();

            List<Product> products = _db.VisibleProducts.Include(p => p.Category).ToList();
            ProductsController.FillSoldCounts(_db, products);

            model.Deals = products
                .Where(p => p.HasActiveDiscount)
                .OrderByDescending(p => p.DiscountPercent)
                .Take(4)
                .ToList();

            model.Popular = products
                .Where(p => p.SoldCount > 0)
                .OrderByDescending(p => p.SoldCount)
                .ThenBy(p => p.Name)
                .Take(4)
                .ToList();

            model.MostSearched = products
                .Where(p => p.SearchCount > 0)
                .OrderByDescending(p => p.SearchCount)
                .ThenBy(p => p.Name)
                .FirstOrDefault();

            return View(model);
        }

        // Shown for an address that does not exist (code 404) and for an unexpected error (code 500).
        // Program.cs sends these requests here.
        public IActionResult Error(int code = 500)
        {
            if (code == 404)
            {
                return NotFoundPage(Text.T("The page you asked for does not exist."));
            }

            ViewBag.Code = code;
            return View();
        }
    }
}
