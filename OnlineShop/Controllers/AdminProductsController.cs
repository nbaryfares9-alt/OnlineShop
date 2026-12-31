using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Filters;
using OnlineShop.Models;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    // The administrator manages the products: add, edit, hide, remove, stock, prices and discounts
    [RequireRole(Roles.Admin)]
    public class AdminProductsController : BaseController
    {
        private readonly IWebHostEnvironment _environment;

        public AdminProductsController(ShopDbContext db, IWebHostEnvironment environment) : base(db)
        {
            _environment = environment;
        }

        // GET: /AdminProducts
        [HttpGet]
        public IActionResult Index()
        {
            // Hidden products are in the list too. Removed products are not.
            List<Product> products = _db.Products
                .Include(p => p.Category)
                .Where(p => !p.IsRemoved)
                .OrderBy(p => p.Category!.Name)
                .ThenBy(p => p.Name)
                .ToList();

            return View(products);
        }

        // GET: /AdminProducts/Create
        [HttpGet]
        public IActionResult Create()
        {
            ProductFormViewModel model = new ProductFormViewModel();
            SuggestDiscountDates(model);
            model.Categories = _db.Categories.OrderBy(c => c.Name).ToList();
            return View(model);
        }

        // POST: /AdminProducts/Create
        [HttpPost]
        public IActionResult Create(ProductFormViewModel model)
        {
            if (model.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Choose a picture for the product");
            }

            CheckProductRules(model, null);

            if (!ModelState.IsValid)
            {
                model.Categories = _db.Categories.OrderBy(c => c.Name).ToList();
                return View(model);
            }

            Product product = new Product();
            CopyFormToProduct(model, product);
            product.ImageUrl = SaveImage(model.ImageFile!);

            _db.Products.Add(product);
            _db.SaveChanges();

            TempData["Success"] = Text.T("{0} was added to the shop.", product.Name);
            return RedirectToAction("Index");
        }

        // GET: /AdminProducts/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Product? product = _db.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);

            if (product == null)
            {
                return NotFoundPage(Text.T("This product does not exist."));
            }

            ProductFormViewModel model = new ProductFormViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Specifications = product.Specifications,
                IsHidden = product.IsHidden,
                CurrentImageUrl = product.ImageUrl,
                DiscountPrice = product.DiscountPrice,
                DiscountStart = product.DiscountStart,
                DiscountEnd = product.DiscountEnd,
                Categories = _db.Categories.OrderBy(c => c.Name).ToList()
            };

            if (product.DiscountPrice == null)
            {
                SuggestDiscountDates(model);
            }

            return View(model);
        }

        // POST: /AdminProducts/Edit/5
        [HttpPost]
        public IActionResult Edit(ProductFormViewModel model)
        {
            Product? product = _db.Products.FirstOrDefault(p => p.Id == model.Id && !p.IsRemoved);

            if (product == null)
            {
                return NotFoundPage(Text.T("This product does not exist."));
            }

            CheckProductRules(model, product);

            if (!ModelState.IsValid)
            {
                model.CurrentImageUrl = product.ImageUrl;
                model.Categories = _db.Categories.OrderBy(c => c.Name).ToList();
                return View(model);
            }

            CopyFormToProduct(model, product);

            // A new picture was chosen: it replaces the old one
            if (model.ImageFile != null)
            {
                product.ImageUrl = SaveImage(model.ImageFile);
            }

            _db.SaveChanges();

            TempData["Success"] = Text.T("{0} was updated.", product.Name);
            return RedirectToAction("Index");
        }

        // POST: /AdminProducts/AddStock   (stock replenishment: adds units to the stock)
        [HttpPost]
        public IActionResult AddStock(int id, int amount)
        {
            Product? product = _db.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);

            if (product == null)
            {
                return NotFoundPage(Text.T("This product does not exist."));
            }

            if (amount < 1 || amount > 10000)
            {
                TempData["Error"] = Text.T("The number of units to add must be between 1 and 10,000.");
            }
            else
            {
                product.StockQuantity += amount;
                _db.SaveChanges();
                TempData["Success"] = Text.T("{0} units were added to {1}. Stock now: {2}.", amount, product.Name, product.StockQuantity);
            }

            return RedirectToAction("Index");
        }

        // POST: /AdminProducts/ToggleHidden   (hides a product, or shows it again)
        [HttpPost]
        public IActionResult ToggleHidden(int id)
        {
            Product? product = _db.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);

            if (product == null)
            {
                return NotFoundPage(Text.T("This product does not exist."));
            }

            product.IsHidden = !product.IsHidden;
            _db.SaveChanges();

            TempData["Success"] = product.IsHidden
                ? Text.T("{0} is now hidden. Customers and the AI assistant do not see it.", product.Name)
                : Text.T("{0} is shown in the shop again.", product.Name);
            return RedirectToAction("Index");
        }

        // POST: /AdminProducts/Remove
        [HttpPost]
        public IActionResult Remove(int id)
        {
            Product? product = _db.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);

            if (product == null)
            {
                return NotFoundPage(Text.T("This product does not exist."));
            }

            // The row is only marked as removed. It stays in the database,
            // so the orders that contain this product are preserved.
            product.IsRemoved = true;

            // The product also leaves every cart it is in
            _db.CartItems.RemoveRange(_db.CartItems.Where(i => i.ProductId == id));
            _db.SaveChanges();

            TempData["Success"] = Text.T("{0} was removed from the shop. Previous orders were not changed.", product.Name);
            return RedirectToAction("Index");
        }

        // ---------- Helpers ----------

        // Rules that Data Annotations cannot express: the category, the picture file, the currency and the discount.
        // "saved" is the product as it is in the database now, or null for a new product.
        private void CheckProductRules(ProductFormViewModel model, Product? saved)
        {
            if (model.PriceCurrency != "USD" && model.PriceCurrency != "ILS")
            {
                ModelState.AddModelError("PriceCurrency", "Choose the currency of the price: dollars or shekels");
            }
            else if (model.Price != null && InDollars(model, model.Price.Value) < 0.01m)
            {
                ModelState.AddModelError("Price", "This price is lower than one cent");
            }

            if (model.CategoryId != null && !_db.Categories.Any(c => c.Id == model.CategoryId))
            {
                ModelState.AddModelError("CategoryId", "This category does not exist");
            }

            if (model.ImageFile != null)
            {
                string extension = Path.GetExtension(model.ImageFile.FileName).ToLower();
                string[] allowed = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError("ImageFile", "The picture must be a JPG, PNG or WEBP file");
                }
                else if (model.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "The picture can be up to 2 MB");
                }
            }

            // The two dates of the form are filled in advance, so only the discount price says if there is a discount
            bool noDiscount = model.DiscountPrice == null;
            bool fullDiscount = model.DiscountPrice != null && model.DiscountStart != null && model.DiscountEnd != null;

            if (!noDiscount && !fullDiscount)
            {
                ModelState.AddModelError("DiscountPrice", "A discount needs a first day and a last day");
            }
            else if (fullDiscount)
            {
                if (model.Price != null && model.DiscountPrice >= model.Price)
                {
                    ModelState.AddModelError("DiscountPrice", "The discount price must be lower than the regular price");
                }

                if (model.DiscountEnd < model.DiscountStart)
                {
                    ModelState.AddModelError("DiscountEnd", "The last day cannot be before the first day");
                }
                else if ((model.DiscountEnd!.Value - model.DiscountStart!.Value).TotalDays > 6)
                {
                    // The first day and the last day both count: a first day and 6 more days are 7 days
                    ModelState.AddModelError("DiscountEnd", "A discount can last at most 7 days");
                }
                else
                {
                    // A discount that already ended cannot be typed.
                    // An old discount of the product that was not touched in the form is left as it is.
                    bool sameAsSaved = saved != null
                        && saved.DiscountStart == model.DiscountStart.Value.Date
                        && saved.DiscountEnd == model.DiscountEnd.Value.Date;

                    if (model.DiscountEnd.Value.Date < DateTime.Today && !sameAsSaved)
                    {
                        ModelState.AddModelError("DiscountEnd", "These dates are in the past. The last day of the discount must be today or later.");
                    }
                }
            }
        }

        // The date fields of a form without a discount show real dates: from today, for the 7 days a discount can last
        private static void SuggestDiscountDates(ProductFormViewModel model)
        {
            model.DiscountStart = DateTime.Today;
            model.DiscountEnd = DateTime.Today.AddDays(6);
        }

        // A price of the form, in dollars: a price that was typed in shekels is converted
        private decimal InDollars(ProductFormViewModel model, decimal price)
        {
            return model.PriceCurrency == "ILS" ? Text.ShekelsToDollars(price) : price;
        }

        private void CopyFormToProduct(ProductFormViewModel model, Product product)
        {
            product.Name = model.Name.Trim();
            product.Description = model.Description.Trim();
            product.CategoryId = model.CategoryId!.Value;
            product.Price = InDollars(model, model.Price!.Value);
            product.StockQuantity = model.StockQuantity!.Value;
            product.Specifications = model.Specifications.Trim();
            product.IsHidden = model.IsHidden;
            product.DiscountPrice = model.DiscountPrice == null ? null : InDollars(model, model.DiscountPrice.Value);

            // Without a discount price there is no discount, so the dates are not saved
            product.DiscountStart = model.DiscountPrice == null ? null : model.DiscountStart?.Date;
            product.DiscountEnd = model.DiscountPrice == null ? null : model.DiscountEnd?.Date;
        }

        // Saves the uploaded picture in wwwroot/images/products under a new unique name,
        // and returns its address for the ImageUrl column
        private string SaveImage(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLower();
            string path = Path.Combine(_environment.WebRootPath, "images", "products", fileName);

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/images/products/" + fileName;
        }
    }
}
