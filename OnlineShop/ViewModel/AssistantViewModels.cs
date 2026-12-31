namespace OnlineShop.ViewModel
{
    // The JSON the browser sends to /Assistant/Ask:   { "question": "Laptop under $800 with 16 GB RAM" }
    public class AskRequest
    {
        public string? Question { get; set; }
    }

    // What the AI model returns to our server (JSON inside its answer)
    public class AiAnswer
    {
        // "recommend", "compare", "info" or "none"
        public string Kind { get; set; } = "none";

        // The explanation in words
        public string Answer { get; set; } = "";

        // Ids of products of the shop. The server checks each one against the database.
        public List<int> ProductIds { get; set; } = new List<int>();

        // The highest price the customer agreed to pay ("up to 600 shekels"), and its currency: "USD" or "ILS".
        // Null when the question has no budget. The server uses it to check the recommended products.
        public decimal? MaxPrice { get; set; }
        public string? PriceCurrency { get; set; }
    }

    // The JSON our server sends back to the browser
    public class AssistantReply
    {
        public string Answer { get; set; } = "";
        public List<AssistantProduct> Products { get; set; } = new List<AssistantProduct>();
        public AssistantComparison? Comparison { get; set; }
    }

    // One product card in the chat. Every value is read from the database, not from the AI.
    public class AssistantProduct
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string Price { get; set; } = "";
        public string? OriginalPrice { get; set; }      // only when a discount is active
        public string? Saving { get; set; }             // "You save $30.00", only when a discount is active
        public int StockQuantity { get; set; }
        public List<string> Specifications { get; set; } = new List<string>();
    }

    // A table that compares two products
    public class AssistantComparison
    {
        public List<string> ProductNames { get; set; } = new List<string>();
        public List<ComparisonRow> Rows { get; set; } = new List<ComparisonRow>();
    }

    public class ComparisonRow
    {
        public string Name { get; set; } = "";
        public List<string> Values { get; set; } = new List<string>();
    }
}
