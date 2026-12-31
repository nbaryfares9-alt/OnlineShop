using OnlineShop.Models;

namespace OnlineShop.ViewModel
{
    // The home page
    public class HomeViewModel
    {
        // Number of products in the shop, counted in the database
        public int ProductCount { get; set; }

        public List<Category> Categories { get; set; } = new List<Category>();

        // Products with a discount that is active today
        public List<Product> Deals { get; set; } = new List<Product>();

        // The products that were sold the most
        public List<Product> Popular { get; set; } = new List<Product>();

        // The product that the searches of the catalog found the most times, or null before the first search
        public Product? MostSearched { get; set; }
    }

    // The catalog page: the products that were found, and the search values that were typed
    public class CatalogViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();

        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }
        public bool OnSaleOnly { get; set; }
        public string? Sort { get; set; }

        // Shown when a search value was not valid, for example a minimum price above the maximum
        public string? Warning { get; set; }
    }
}
