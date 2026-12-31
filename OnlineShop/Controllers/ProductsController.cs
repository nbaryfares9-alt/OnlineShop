using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    // The catalog and the product page. Open to everybody, including guests.
    public class ProductsController : BaseController
    {
        public ProductsController(ShopDbContext db) : base(db)
        {
        }

        // GET: /Products?search=laptop&categoryId=1&minPrice=300&maxPrice=900&inStockOnly=true&onSaleOnly=true&sort=price_asc
        [HttpGet]
        public IActionResult Index(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice,
                                   bool inStockOnly, bool onSaleOnly, string? sort)
        {
            CatalogViewModel model = new CatalogViewModel
            {
                Search = search?.Trim(),
                CategoryId = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                InStockOnly = inStockOnly,
                OnSaleOnly = onSaleOnly,
                Sort = sort,
                // With the visible products of each category: the first one gives the category its picture
                Categories = _db.Categories
                    .Include(c => c.Products.Where(p => !p.IsHidden && !p.IsRemoved))
                    .OrderBy(c => c.Name)
                    .ToList()
            };

            // A price that is not a number (for example "abc") arrives here as an error of the model state
            if (!ModelState.IsValid)
            {
                model.Warning = Text.T("A price must be a number, for example 250 or 499.99. The price filter was not used.");
                model.MinPrice = null;
                model.MaxPrice = null;
            }
            else if (minPrice < 0 || maxPrice < 0)
            {
                model.Warning = Text.T("A price cannot be negative. The price filter was not used.");
                model.MinPrice = null;
                model.MaxPrice = null;
            }
            else if (minPrice > maxPrice)
            {
                model.Warning = Text.T("The minimum price is higher than the maximum price. The price filter was not used.");
                model.MinPrice = null;
                model.MaxPrice = null;
            }

            // ---------- Search and category: in the database ----------

            IQueryable<Product> query = _db.VisibleProducts.Include(p => p.Category);

            if (!string.IsNullOrEmpty(model.Search))
            {
                // Full or partial name, category name, or a keyword from the description or the specifications
                string text = model.Search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(text)
                                      || p.Category!.Name.ToLower().Contains(text)
                                      || p.Description.ToLower().Contains(text)
                                      || p.Specifications.ToLower().Contains(text));
            }

            if (model.CategoryId != null)
            {
                query = query.Where(p => p.CategoryId == model.CategoryId);
            }

            if (model.InStockOnly)
            {
                query = query.Where(p => p.StockQuantity > 0);
            }

            List<Product> products = query.ToList();

            // Every product that a search found gets one more search. The home page shows the most searched product.
            if (!string.IsNullOrEmpty(model.Search))
            {
                foreach (Product product in products)
                {
                    product.SearchCount++;
                }

                _db.SaveChanges();
            }

            // ---------- Price and discount: by the price the customer pays today ----------
            // The customer types the range in the currency that is shown. The prices in the database are in dollars.

            if (model.MinPrice != null)
            {
                products = products.Where(p => p.CurrentPrice >= Text.ToDollars(model.MinPrice.Value)).ToList();
            }

            if (model.MaxPrice != null)
            {
                products = products.Where(p => p.CurrentPrice <= Text.ToDollars(model.MaxPrice.Value)).ToList();
            }

            if (model.OnSaleOnly)
            {
                products = products.Where(p => p.HasActiveDiscount).ToList();
            }

            // ---------- Sorting ----------

            FillSoldCounts(_db, products);

            if (sort == "price_asc")
            {
                products = products.OrderBy(p => p.CurrentPrice).ToList();
            }
            else if (sort == "price_desc")
            {
                products = products.OrderByDescending(p => p.CurrentPrice).ToList();
            }
            else if (sort == "popular")
            {
                products = products.OrderByDescending(p => p.SoldCount).ThenBy(p => p.Name).ToList();
            }
            else
            {
                // Default order: by category, and by name inside the category
                products = products.OrderBy(p => p.Category!.Name).ThenBy(p => p.Name).ToList();
            }

            model.Products = products;
            return View(model);
        }

        // GET: /Products/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            Product? product = _db.VisibleProducts
                .Include(p => p.Category)
                .Include(p => p.MoreImages)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                // Also for a hidden or a removed product: for the customer it does not exist
                return NotFoundPage(Text.T("This product does not exist in the shop."));
            }

            return View(product);
        }

        // Popularity = total quantity of the product in all the orders.
        // An order is created only after a successful payment, so every order counts, whatever its delivery status is.
        public static void FillSoldCounts(ShopDbContext db, List<Product> products)
        {
            Dictionary<int, int> sold = db.OrderItems
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) })
                .ToDictionary(x => x.ProductId, x => x.Quantity);

            foreach (Product product in products)
            {
                product.SoldCount = sold.ContainsKey(product.Id) ? sold[product.Id] : 0;
            }
        }
    }
}
