using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    // The AI shopping assistant. Open to everybody, including guests.
    //
    // Communication flow:
    //   1. The browser sends the question to this controller (POST /Assistant/Ask, JSON).
    //   2. The server reads the products of the shop from the database.
    //   3. The server sends the question and the products to the external AI API (AiService).
    //   4. The server checks the product ids the AI returned against the database,
    //      and answers the browser with JSON. Names, prices, specifications and stock come from the database.
    //
    // The assistant only reads. It has no code that changes prices, stock, orders or payments.
    public class AssistantController : BaseController
    {
        // One visitor may ask at most 10 questions a minute
        private const int MaxQuestionsPerMinute = 10;

        private readonly AiService _ai;
        private readonly CartService _cartService;
        private readonly ILogger<AssistantController> _logger;

        public AssistantController(ShopDbContext db, AiService ai, CartService cartService, ILogger<AssistantController> logger) : base(db)
        {
            _ai = ai;
            _cartService = cartService;
            _logger = logger;
        }

        // Counts the questions of this visitor in the session. A new count starts every minute.
        private bool TooManyQuestions()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long minuteStart = long.Parse(HttpContext.Session.GetString("AiMinuteStart") ?? "0");
            int count = HttpContext.Session.GetInt32("AiQuestionCount") ?? 0;

            if (now - minuteStart >= 60)
            {
                minuteStart = now;
                count = 0;
            }

            if (count >= MaxQuestionsPerMinute)
            {
                return true;
            }

            HttpContext.Session.SetString("AiMinuteStart", minuteStart.ToString());
            HttpContext.Session.SetInt32("AiQuestionCount", count + 1);
            return false;
        }

        // POST: /Assistant/Ask
        // Request:  { "question": "..." }
        // Response: 200 { "answer": "...", "products": [...], "comparison": {...} }
        //           400, 429, 502, 503 or 504 { "error": "..." }
        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AskRequest request)
        {
            string question = (request.Question ?? "").Trim();

            if (question.Length == 0)
            {
                return BadRequest(new { error = Text.T("Please type a question.") });
            }

            if (question.Length > 300)
            {
                return BadRequest(new { error = Text.T("The question is too long. Please use up to 300 characters.") });
            }

            if (TooManyQuestions())
            {
                // 429 Too Many Requests
                return StatusCode(429, new { error = Text.T("Too many questions in a short time. Please wait a minute and try again.") });
            }

            // Hidden and removed products are not sent to the AI at all
            List<Product> products = _db.VisibleProducts.Include(p => p.Category).ToList();

            // How many units of each product were sold, for questions like "what is the best seller?"
            ProductsController.FillSoldCounts(_db, products);

            AiAnswer aiAnswer;

            try
            {
                // The previous question and answer of this visitor are sent too,
                // so a question like "how much do I save on it?" is understood
                aiAnswer = await _ai.AskAsync(question, products, HttpContext.Session.GetString("AssistantPreviousTurn") ?? "", DescribeVisitor());
            }
            catch (OperationCanceledException)
            {
                // 504 Gateway Timeout: the AI service did not answer in time
                _logger.LogWarning("AI request failed: no answer in time");
                return StatusCode(504, new { error = Text.T("The assistant took too long to answer. Please try again. You can keep using the shop as usual.") });
            }
            catch (InvalidOperationException exception)
            {
                // 503 Service Unavailable: no API key or address in the settings
                _logger.LogWarning("AI request failed: {Reason}", exception.Message);
                return StatusCode(503, new { error = Text.T("The assistant is not available right now. You can keep using the shop as usual.") });
            }
            catch (Exception exception) when (exception is HttpRequestException || exception is JsonException || exception is KeyNotFoundException)
            {
                // 502 Bad Gateway: the AI service could not be reached, or it returned an error or an unexpected answer.
                // The reason is written to the server log (the terminal window), never to the customer.
                _logger.LogWarning("AI request failed: {Reason}", exception.Message);
                return StatusCode(502, new { error = Text.T("The assistant is not available right now. You can keep using the shop as usual.") });
            }

            AssistantReply reply = BuildReply(aiAnswer, products);

            // Remembered in the session for the next question: the question, the answer and the ids of the shown products
            HttpContext.Session.SetString("AssistantPreviousTurn",
                "Question: " + question
                + "\nAnswer: " + reply.Answer
                + "\nIds of the products shown with the answer: " + string.Join(", ", reply.Products.Select(p => p.Id)));

            return Json(reply);
        }

        // A few lines about the visitor who asks, for questions like "what is in my cart?" or "where is my order?".
        // Only shop data is written here: no name, no email and no payment details.
        private string DescribeVisitor()
        {
            string notes = CurrentRole == Roles.Admin ? "The visitor is the administrator of the shop."
                         : CurrentUserId != null ? "The visitor is a logged-in customer."
                         : "The visitor is a guest (not logged in).";

            // The cart, with the total that the cart page shows
            Cart? cart = _cartService.FindCart();
            List<CartItem> lines = cart == null
                ? new List<CartItem>()
                : cart.Items.Where(i => i.Product != null && !i.Product.IsHidden && !i.Product.IsRemoved).ToList();

            if (lines.Count == 0)
            {
                notes += "\nCart: empty.";
            }
            else
            {
                notes += "\nCart: " + string.Join("; ", lines.Select(i => i.Quantity + " x " + i.Product!.Name))
                       + ". Cart total: " + Text.Price(lines.Sum(i => i.Product!.CurrentPrice * i.Quantity)) + ".";
            }

            // The last five orders of a logged-in customer
            if (CurrentRole == Roles.Customer)
            {
                List<Order> orders = _db.Orders
                    .Include(o => o.Items)
                    .Where(o => o.UserId == CurrentUserId)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .ToList();

                notes += orders.Count == 0
                    ? "\nOrders: none yet."
                    : "\nOrders (newest first): " + string.Join("; ", orders.Select(o =>
                        "order #" + o.Id + ", status " + o.Status + ", " + string.Join(" + ", o.Items.Select(i => i.Quantity + " x " + i.ProductName))));
            }

            return notes;
        }

        // Turns the answer of the AI into the reply for the browser.
        // Every product id is checked here, and every detail of a product is taken from the database.
        private AssistantReply BuildReply(AiAnswer aiAnswer, List<Product> products)
        {
            string NothingFound = Text.T("No suitable products were found in the shop for this request.");

            AssistantReply reply = new AssistantReply { Answer = aiAnswer.Answer };

            // Ids that do not exist, or belong to a hidden or removed product, are not in the list, so they are ignored
            List<Product> chosen = new List<Product>();
            foreach (int id in aiAnswer.ProductIds.Distinct())
            {
                Product? product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    chosen.Add(product);
                }
            }

            if (aiAnswer.Kind == "recommend")
            {
                // The budget is checked here, with the database prices: a product above it is not shown
                if (aiAnswer.MaxPrice != null)
                {
                    bool inShekels = aiAnswer.PriceCurrency == "ILS" || (aiAnswer.PriceCurrency != "USD" && Text.IsShekel);
                    decimal maxDollars = inShekels ? aiAnswer.MaxPrice.Value / Text.UsdToIlsRate : aiAnswer.MaxPrice.Value;

                    chosen = chosen.Where(p => p.CurrentPrice <= maxDollars).ToList();
                }

                // A recommendation: only products that are in stock, and at most three
                chosen = chosen.Where(p => p.IsInStock).Take(3).ToList();

                if (chosen.Count == 0)
                {
                    reply.Answer = NothingFound;
                }
            }
            else if (aiAnswer.Kind == "compare")
            {
                chosen = chosen.Take(2).ToList();

                if (chosen.Count == 2)
                {
                    reply.Comparison = BuildComparison(chosen[0], chosen[1]);

                    // The sentence about the prices is written by the server from the database prices
                    reply.Answer += " " + ComparePrices(chosen[0], chosen[1]);
                }
                else
                {
                    chosen.Clear();
                    reply.Answer = Text.T("I could not find two products of the shop to compare. Please write the names of both products.");
                }
            }
            else if (aiAnswer.Kind == "info")
            {
                chosen = chosen.Take(3).ToList();
            }
            else
            {
                chosen.Clear();
            }

            if (string.IsNullOrWhiteSpace(reply.Answer))
            {
                reply.Answer = chosen.Count > 0 ? Text.T("Here is what I found in the shop:") : NothingFound;
            }

            foreach (Product product in chosen)
            {
                reply.Products.Add(new AssistantProduct
                {
                    Id = product.Id,
                    Name = product.Name,
                    Category = Text.T(product.Category!.Name),
                    ImageUrl = product.ImageUrl,
                    Price = Text.Price(product.CurrentPrice),
                    OriginalPrice = product.HasActiveDiscount ? Text.Price(product.Price) : null,
                    Saving = product.HasActiveDiscount ? Text.T("You save {0}", Text.Price(product.Price - product.CurrentPrice)) : null,
                    StockQuantity = product.StockQuantity,
                    Specifications = product.GetSpecificationLines()
                });
            }

            return reply;
        }

        // The comparison table: price, stock, and every specification that at least one of the two products has.
        // A specification that a product does not have is shown as "Not available".
        private AssistantComparison BuildComparison(Product first, Product second)
        {
            AssistantComparison comparison = new AssistantComparison();
            comparison.ProductNames.Add(first.Name);
            comparison.ProductNames.Add(second.Name);

            comparison.Rows.Add(new ComparisonRow
            {
                Name = Text.T("Price"),
                Values = { Text.Price(first.CurrentPrice), Text.Price(second.CurrentPrice) }
            });
            comparison.Rows.Add(new ComparisonRow
            {
                Name = Text.T("Stock"),
                Values = { StockText(first), StockText(second) }
            });

            Dictionary<string, string> firstSpecs = ReadSpecifications(first);
            Dictionary<string, string> secondSpecs = ReadSpecifications(second);

            foreach (string name in firstSpecs.Keys.Union(secondSpecs.Keys))
            {
                comparison.Rows.Add(new ComparisonRow
                {
                    Name = name,
                    Values =
                    {
                        firstSpecs.ContainsKey(name) ? firstSpecs[name] : Text.T("Not available"),
                        secondSpecs.ContainsKey(name) ? secondSpecs[name] : Text.T("Not available")
                    }
                });
            }

            return comparison;
        }

        private string ComparePrices(Product first, Product second)
        {
            if (first.CurrentPrice == second.CurrentPrice)
            {
                return Text.T("Both cost {0}.", Text.Price(first.CurrentPrice));
            }

            Product cheaper = first.CurrentPrice < second.CurrentPrice ? first : second;
            Product other = cheaper == first ? second : first;

            return Text.T("{0} is cheaper: {1} against {2}.",
                          cheaper.Name, Text.Price(cheaper.CurrentPrice), Text.Price(other.CurrentPrice));
        }

        private string StockText(Product product)
        {
            return product.IsInStock ? Text.T("{0} in stock", product.StockQuantity) : Text.T("Out of Stock");
        }

        // "RAM: 16 GB; Storage: 512 GB SSD"  ->  { "RAM": "16 GB", "Storage": "512 GB SSD" }
        private static Dictionary<string, string> ReadSpecifications(Product product)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();

            foreach (string line in product.GetSpecificationLines())
            {
                int colon = line.IndexOf(':');
                if (colon > 0)
                {
                    result[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
                }
            }

            return result;
        }
    }
}
