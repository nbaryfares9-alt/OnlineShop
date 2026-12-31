using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;

namespace OnlineShop.Controllers
{
    // The administrator manages the product categories
    [RequireRole(Roles.Admin)]
    public class AdminCategoriesController : BaseController
    {
        public AdminCategoriesController(ShopDbContext db) : base(db)
        {
        }

        // GET: /AdminCategories
        [HttpGet]
        public IActionResult Index()
        {
            List<Category> categories = _db.Categories
                .Include(c => c.Products.Where(p => !p.IsRemoved))
                .OrderBy(c => c.Name)
                .ToList();

            return View(categories);
        }

        // POST: /AdminCategories/Create
        [HttpPost]
        public IActionResult Create(string? name)
        {
            string? problem = FindNameProblem(name, 0);

            if (problem != null)
            {
                TempData["Error"] = problem;
            }
            else
            {
                _db.Categories.Add(new Category { Name = name!.Trim() });
                _db.SaveChanges();
                TempData["Success"] = Text.T("The category {0} was added.", name.Trim());
            }

            return RedirectToAction("Index");
        }

        // POST: /AdminCategories/Rename
        [HttpPost]
        public IActionResult Rename(int id, string? name)
        {
            Category? category = _db.Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFoundPage(Text.T("This category does not exist."));
            }

            string? problem = FindNameProblem(name, id);

            if (problem != null)
            {
                TempData["Error"] = problem;
            }
            else
            {
                category.Name = name!.Trim();
                _db.SaveChanges();
                TempData["Success"] = Text.T("The category was renamed to {0}.", category.Name);
            }

            return RedirectToAction("Index");
        }

        // POST: /AdminCategories/Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Category? category = _db.Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFoundPage(Text.T("This category does not exist."));
            }

            // Products that were removed from the shop still belong to the category (their orders are kept),
            // so they count here too
            if (_db.Products.Any(p => p.CategoryId == id))
            {
                TempData["Error"] = Text.T("The category {0} has products, so it cannot be deleted. Move its products to another category first.", category.Name);
            }
            else
            {
                _db.Categories.Remove(category);
                _db.SaveChanges();
                TempData["Success"] = Text.T("The category {0} was deleted.", category.Name);
            }

            return RedirectToAction("Index");
        }

        // Returns null when the name is valid, or the reason it is not
        private string? FindNameProblem(string? name, int ownId)
        {
            name = (name ?? "").Trim();

            if (name.Length < 2 || name.Length > 40)
            {
                return Text.T("A category name must have 2 to 40 characters.");
            }

            if (_db.Categories.Any(c => c.Id != ownId && c.Name.ToLower() == name.ToLower()))
            {
                return Text.T("A category with the name {0} already exists.", name);
            }

            return null;
        }
    }
}
