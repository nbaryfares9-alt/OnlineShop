using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OnlineShop.Models;
using OnlineShop.ViewModel;

namespace OnlineShop.Services
{
    // Calls the external AI API. This code runs on the server only:
    // the browser never talks to the AI service and never sees the API key.
    //
    // Settings (appsettings.json, section "Ai"): BaseUrl, Model, ApiKey, TimeoutSeconds.
    public class AiService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;
        private readonly SiteText _text;

        public AiService(HttpClient http, IConfiguration configuration, SiteText text)
        {
            _http = http;
            _configuration = configuration;
            _text = text;
        }

        // The rules the AI model must follow. They are sent with every question.
        private const string Instructions =
            "You are the shopping assistant of TechNova, an online electronics shop. " +
            "You get a customer's question, a short summary of the shop and the full list of the shop's products as JSON. " +
            "Use ONLY the products and the values of that list. Never invent a product, a price or a specification.\n" +
            "Answer with one JSON object and nothing else: " +
            "{\"kind\": \"recommend\" | \"compare\" | \"info\" | \"none\", \"answer\": \"text\", \"productIds\": [numbers], " +
            "\"maxPrice\": number or null, \"priceCurrency\": \"USD\" | \"ILS\" | null}\n" +
            "\"maxPrice\" is the highest price the customer agreed to pay, when the question has one (\"up to 600\", \"under 200 dollars\"), " +
            "and \"priceCurrency\" is its currency (see rule 9). Without a budget both are null.\n" +
            "Rules:\n" +
            "1. kind \"recommend\": the customer is looking for products (by category, budget or features). " +
            "Choose at most 3 products that match ALL the stated requirements and have stock above 0. " +
            "Choose only products of the kind that was asked for: headphones and earbuds are one kind, a speaker is another kind. " +
            "Never add a product of another kind to reach 3. " +
            "Never choose a product that contradicts a requirement, for example a price above the budget or less memory than asked. " +
            "When no product matches, use kind \"none\".\n" +
            "2. kind \"compare\": the customer wants to compare two products of the list. Put exactly these two ids in productIds, " +
            "and explain the main differences in their specifications. Do not say which one is cheaper: " +
            "the shop adds the price comparison itself, from its database.\n" +
            "3. kind \"info\": a question about the price, the stock or a feature of specific products. Put their ids in productIds.\n" +
            "4. When the customer asks about a specification that is not written in the product's specifications, " +
            "say clearly that this information is not available in the product specifications. Never guess it, " +
            "also not when products of that kind usually have the feature, and also not in a short follow-up question " +
            "like \"does it have a microphone?\": the feature must be written in the specifications or the description of that product.\n" +
            "5. kind \"none\": nothing in the list matches, or the question is not about the shop's products. " +
            "productIds is empty, and the answer says so politely.\n" +
            "6. General questions about the shop are answered from the data you got, with kind \"info\": " +
            "how many products or categories the shop has, the best seller (the most sold or most popular product), " +
            "the most searched product and the product with the biggest discount (also asked as the best deal or the best offer). " +
            "Take these answers from the shop summary and do not work them out yourself: " +
            "\"bestSellerId\", \"mostSearchedId\" and \"biggestDiscountId\" are the ids of these products. " +
            "Put the id of that product in productIds, and write its name in the answer (never an id number). You may write the numbers of the shop summary in the answer. " +
            "When an id of the summary is null, say that there is no such information yet.\n" +
            "7. After the question you may get the previous question and answer of the same conversation. " +
            "When the new question points back to them (\"it\", \"this one\", \"this purchase\", \"the second one\"), " +
            "it is about the products that were shown with the previous answer: use their ids.\n" +
            "8. A question about how much the customer saves on a product: use kind \"info\" with that product. " +
            "Do not write the amount: say that the saving is shown on the product card under your answer. " +
            "When \"discountPercent\" of the product is 0, say that it has no discount now.\n" +
            "9. Prices and currencies: every product has \"priceUsd\" (US dollars) and \"priceIls\" (Israeli shekels). " +
            "When the customer names a currency (dollar, $, USD, shekel, NIS, ILS, the ₪ sign, or these words in Hebrew), " +
            "compare the budget with the price in THAT currency. When no currency is named, use the display currency that is written after the question. " +
            "The shop keeps its prices in dollars and shows shekels with the fixed rate \"usdToIlsRate\" of the shop summary. " +
            "You may tell this rate, and you may convert an amount the customer asks about with it.\n" +
            "10. The cheapest or the most expensive product, of the whole shop or of one category: take the id from the shop summary " +
            "(\"cheapestId\", \"mostExpensiveId\", and the same two inside \"categories\"), with kind \"info\". Do not work it out yourself.\n" +
            "11. Questions about the visitor's own cart or orders are answered only from the \"About the visitor\" lines, with kind \"info\" and empty productIds. " +
            "You may repeat the cart total and the order numbers exactly as they are written there. " +
            "The meaning of an order status: Pending = paid and received, Processing = the shop is preparing it, Shipped = on its way, Delivered = arrived. " +
            "A guest has no orders: say that orders are shown after logging in, on the \"My orders\" page.\n" +
            "12. How the shop works, for questions about it (kind \"info\", empty productIds): " +
            "Anyone can browse, search, filter and fill a cart. Paying needs a free customer account (Register, then Log in). " +
            "To buy: \"Add to Cart\" or \"Buy Now\" on a product, then the cart, then the payment page. " +
            "Payment is by credit card on the site. After the payment the order appears in \"My orders\" with its status. " +
            "The site works in English and Hebrew, and shows prices in dollars or shekels: both are chosen at the top of every page. " +
            "A discount is for a limited time, at most 7 days. A product that is out of stock cannot be bought until it is back in stock. " +
            "The assistant cannot add to the cart, buy, cancel or change anything: it only answers. " +
            "The shop has no information here about delivery times, delivery cost, returns, warranty, physical branches or phone support: " +
            "when asked about one of these, say that this information is not available. Never invent a policy.\n" +
            "13. Speak to the visitor directly and simply, without a title or a name. " +
            "In a Hebrew answer write the names of the pages and buttons as the Hebrew site shows them: " +
            "My orders = ההזמנות שלי, Cart = סל, Add to Cart = הוספה לסל, Buy Now = קנייה מיידית, Register = הרשמה, Log in = כניסה. " +
            "The order statuses in Hebrew: Pending = ממתינה, Processing = בטיפול, Shipped = נשלחה, Delivered = נמסרה.\n" +
            "14. Time: you get the date and the time now in the shop, and you may tell them. " +
            "How long a discount still lasts: a product with a discount has \"discountLastDay\" (the discount is valid until the end of that day) " +
            "and \"discountTimeLeft\" (the time that is left, already counted by the shop and written in the answer language: copy it as it is). Answer with these two values, with kind \"info\" " +
            "and the id of the product, and do not count the time yourself. A product without them has no discount now. " +
            "Write a date in the answer as day.month.year, for example 3.1.2027.\n" +
            "15. The answer is short (at most 3 sentences), plain text, in the answer language that is written after the question. " +
            "Product names always stay in English, exactly as they are in the list. " +
            "The prices of a product already include its discount. " +
            "Do not write price numbers or stock numbers in the answer: the shop shows them next to your answer, " +
            "straight from its database. You may say that a product is cheaper, in stock or out of stock.";

        // "5 days and 4 hours", "3 hours and 20 minutes" or "12 minutes", in the language of the answer.
        // The server counts, so the model does not have to.
        private string TimeLeft(TimeSpan time)
        {
            string days = _text.IsHebrew ? " ימים" : " days";
            string hours = _text.IsHebrew ? " שעות" : " hours";
            string minutes = _text.IsHebrew ? " דקות" : " minutes";
            string and = _text.IsHebrew ? " ו-" : " and ";

            if (time.Days > 0)
            {
                return time.Days + days + and + time.Hours + hours;
            }

            return time.Hours > 0 ? time.Hours + hours + and + time.Minutes + minutes : time.Minutes + minutes;
        }

        // The id of the first product of a sorted list, or null when the list is empty.
        // Products with the same value are ordered by name, like on the home page.
        private static int? Leader(IOrderedEnumerable<Product> sorted)
        {
            return sorted.ThenBy(p => p.Name).FirstOrDefault()?.Id;
        }

        // One HTTP POST request to the AI service. The API key travels in the Authorization header.
        private async Task<HttpResponseMessage> SendAsync(string baseUrl, string apiKey, string requestJson, CancellationToken cancel)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, baseUrl.TrimEnd('/') + "/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            return await _http.SendAsync(request, cancel);
        }

        // Sends the question and the products to the AI model and returns its answer.
        // Throws an exception when the service cannot be reached, is too slow, or returns something unexpected.
        public async Task<AiAnswer> AskAsync(string question, List<Product> products, string previousTurn, string visitorNotes)
        {
            string baseUrl = _configuration["Ai:BaseUrl"] ?? "";
            string model = _configuration["Ai:Model"] ?? "";
            string apiKey = _configuration["Ai:ApiKey"] ?? "";
            int timeoutSeconds = _configuration.GetValue<int>("Ai:TimeoutSeconds", 30);

            if (baseUrl == "" || model == "" || apiKey == "")
            {
                throw new InvalidOperationException("The AI service is not configured.");
            }

            // The product information the model may use: only what is in the database.
            // The prices are sent in the currency the customer sees, so "up to 3000 shekels" is understood.
            var productList = products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                category = p.Category!.Name,
                priceUsd = p.CurrentPrice,
                priceIls = Math.Round(p.CurrentPrice * _text.UsdToIlsRate, 2),
                stock = p.StockQuantity,
                discountPercent = p.HasActiveDiscount ? p.DiscountPercent : 0,
                // A discount is valid until the end of its last day
                discountLastDay = p.HasActiveDiscount ? p.DiscountEnd!.Value.ToString("yyyy-MM-dd") : null,
                discountTimeLeft = p.HasActiveDiscount ? TimeLeft(p.DiscountEnd!.Value.Date.AddDays(1) - DateTime.Now) : null,
                unitsSold = p.SoldCount,
                timesSearched = p.SearchCount,
                description = p.Description,
                specifications = p.Specifications
            });

            // Numbers about the whole shop. The server counts them, so the model does not have to count a long list.
            var shopSummary = new
            {
                totalProducts = products.Count,
                productsInStock = products.Count(p => p.IsInStock),
                productsWithDiscount = products.Count(p => p.HasActiveDiscount),
                usdToIlsRate = _text.UsdToIlsRate,
                cheapestId = Leader(products.OrderBy(p => p.CurrentPrice)),
                mostExpensiveId = Leader(products.OrderByDescending(p => p.CurrentPrice)),
                categories = products.GroupBy(p => p.Category!.Name).ToDictionary(g => g.Key, g => new
                {
                    products = g.Count(),
                    cheapestId = Leader(g.OrderBy(p => p.CurrentPrice)),
                    mostExpensiveId = Leader(g.OrderByDescending(p => p.CurrentPrice))
                }),
                bestSellerId = Leader(products.Where(p => p.SoldCount > 0).OrderByDescending(p => p.SoldCount)),
                mostSearchedId = Leader(products.Where(p => p.SearchCount > 0).OrderByDescending(p => p.SearchCount)),
                biggestDiscountId = Leader(products.Where(p => p.HasActiveDiscount).OrderByDescending(p => p.DiscountPercent))
            };

            var requestBody = new
            {
                model = model,
                temperature = 0,
                response_format = new { type = "json_object" },
                messages = new object[]
                {
                    new { role = "system", content = Instructions },
                    new { role = "user", content = "Shop summary:\n" + JsonSerializer.Serialize(shopSummary)
                                                 + "\n\nProducts of the shop:\n" + JsonSerializer.Serialize(productList)
                                                 + (previousTurn == "" ? "" : "\n\nPrevious question and answer of this conversation:\n" + previousTurn)
                                                 + "\n\nDate and time now in the shop: " + DateTime.Now.ToString("dddd, yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                                                 + "\n\nAbout the visitor:\n" + visitorNotes
                                                 + "\n\nCustomer question: " + question
                                                 + "\n\nDisplay currency: " + (_text.IsShekel ? "Israeli shekels (ILS)" : "US dollars (USD)")
                                                 + "\nAnswer language: " + (_text.IsHebrew ? "Hebrew" : "English") }
                }
            };

            string requestJson = JsonSerializer.Serialize(requestBody);

            // The request is cancelled when the AI service does not answer in time
            using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));

            HttpResponseMessage response = await SendAsync(baseUrl, apiKey, requestJson, timeout.Token);

            // 503 means that the AI service is busy for a moment: the request is sent one more time
            if ((int)response.StatusCode == 503)
            {
                await Task.Delay(1000, timeout.Token);
                response = await SendAsync(baseUrl, apiKey, requestJson, timeout.Token);
            }

            string responseText = await response.Content.ReadAsStringAsync(timeout.Token);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("The AI service answered with status code " + (int)response.StatusCode);
            }

            // The answer of the model is the text in choices[0].message.content. That text is the JSON we asked for.
            using JsonDocument document = JsonDocument.Parse(responseText);
            string content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            // A number that the model wrote inside quotes ("200") is read as a number too
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
            };
            AiAnswer? answer = JsonSerializer.Deserialize<AiAnswer>(content, options);

            if (answer == null)
            {
                throw new JsonException("The AI answer was empty.");
            }

            return answer;
        }
    }
}
