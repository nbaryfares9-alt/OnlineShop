# TechNova – AI-Powered Online Shop

Course project for **Introduction to Computer Communications – Project 2027**.

TechNova is an online shop for consumer electronics. Customers browse real products, fill a cart,
pay through a simulated checkout and can ask an AI assistant that answers only from the products
stored in the shop's database. An administrator manages the products, categories, orders and customers.

| | |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Database | Entity Framework Core with SQLite (`shop.db`) |
| Front end | Razor views, Bootstrap 5, plain CSS and JavaScript |
| AI model | Google Gemini `gemini-3.5-flash-lite`, called from the server |

---

## 1. Getting started, step by step

Follow the steps in this order. Steps 3 and 7 are optional.

### Step 1 – Install the .NET 10 SDK

Download it from https://dotnet.microsoft.com/download and install it.
To check, open a terminal and type `dotnet --version`. The answer starts with `10.`.

### Step 2 – Open a terminal in the project folder

Open a terminal in the folder that holds `OnlineShop.sln` and this file, and go into the project folder:

```
cd OnlineShop
```

All the commands below are typed from this folder.

### Step 3 – Set the AI key (optional)

The AI assistant needs a key of the Google Gemini service. The key is **not** part of the submitted files:
it is kept on the server only, with the .NET "user secrets" tool.

1. Get a free key from Google AI Studio: https://aistudio.google.com/apikey
2. Save it once on this computer:

```
dotnet user-secrets set "Ai:ApiKey" "<your Gemini API key>"
```

Without a key everything else works as usual, and the assistant answers
"The assistant is not available right now". If the key is set while the site is running,
stop the site and start it again.

### Step 4 – Start the site

```
dotnet run --launch-profile https
```

Wait for the line `Now listening on: https://localhost:7080`. Keep this terminal open: closing it,
or pressing Ctrl+C, stops the site.

This one command prepares everything that is not part of the submitted files:

| Created by the command | What it is |
|---|---|
| `bin/` and `obj/` | the compiled application (the first run downloads the packages and builds, so it takes a little longer) |
| `shop.db` | the database, filled with the sample data |

Nothing has to be installed for the database. To start again from zero at any time, delete these
three and run the same command again.

(In Visual Studio: open `OnlineShop.sln`, choose the `https` profile and press F5.)

### Step 5 – Open the shop and log in

Open **https://localhost:7080** in the browser.
If the browser warns about the certificate, stop the site, run `dotnet dev-certs https --trust` once
and start the site again.

Press **Log in** and use one of these accounts:

| Role | Email | Password |
|---|---|---|
| Administrator | admin@technova.com | Admin123! |
| Customer | maya.cohen@example.com | Customer123! |
| Customer | daniel.levi@example.com | Customer123! |
| Customer | noa.friedman@example.com | Customer123! |

New visitors can also register; a registered user is always a customer.

### Step 6 – Buy a product

Log in as a customer, press **Buy Now** on a product (or fill the cart and press **Checkout**),
and pay with one of the test cards. No real payment is made and no card data is saved.

| Card number | Result |
|---|---|
| 4242 4242 4242 4242 | Payment approved |
| 4000 0000 0000 0002 | Card declined |
| 4000 0000 0000 9995 | Not enough funds |

Any name, any future expiry date (chosen from the month and year lists) and any 3 digits.
Every other valid 16-digit number is approved.

After the payment the order appears under **My orders**. Log in as the administrator to see it
under **Orders** and to change its status.

### Step 7 – Look inside the database (optional)

`shop.db` is a SQLite file. To see the tables (for example `Users`, where the registrations and the
hashed passwords are saved, and `Roles`, the two roles that every user points to with `RoleId`),
use the free program **DB Browser for SQLite**:

1. Download it from https://sqlitebrowser.org/dl/ (Windows, macOS or Linux).
   On a Mac with Homebrew: `brew install --cask db-browser-for-sqlite`.
2. Open the program, press **Open Database** and choose `OnlineShop/shop.db`.
3. Open the **Browse Data** tab and choose a table.

Only look at the data while the site is running. To change rows, stop the site first.

### Starting again from clean data

Stop the site (Ctrl+C), delete `shop.db` (and `shop.db-shm`, `shop.db-wal` if they exist) and start
the site again. The sample data, with fresh discounts, is created again.

---

## 2. Who can do what

| | Guest (not logged in) | Customer | Administrator |
|---|---|---|---|
| Browse the catalog, search, see product pages | yes | yes | yes |
| Ask the AI assistant | yes | yes | yes |
| Fill a cart | yes | yes | no |
| Pay (checkout) and see "My orders" | no – sent to the login page | yes, own orders only | no |
| Manage products, categories, orders and customers | no | no (status `403`) | yes |

The permissions are checked on the server before every protected page (`Filters/RequireRoleAttribute.cs`).

---

## 3. What the shop does

### Customers
- Register, log in and log out. Passwords are stored hashed. After a registration the customer logs in
  on the login page. The registration rules:
  - **User name:** 2 to 20 letters and digits without spaces, not used by another account
    (the page says so while typing).
  - **Email:** with a real ending (`.com`, `.co.il` ...), not used by another account.
  - **Password:** at least 8 characters with a capital letter, a small letter and a digit, typed twice.
    A "Show" button shows the password.
- Home page with the number of products in the shop ("In the shop right now: 58 products"). The number is
  counted in the database on every visit, so it changes when the administrator adds, hides or removes a product.
- Home page with three tiles that are chosen again from the database on every visit: the **best seller**
  (most units sold), the **biggest discount** (highest active discount in percent) and the **most searched**
  product (column `SearchCount`: every catalog search adds 1 to each product it finds).
  A tile without a candidate is not shown.
- Header on every page: the search, the clock and the date, and a link to every category.
- Catalog with search (name, category or keyword), filters (category, price range, in stock, on sale)
  and sorting (price up, price down, popularity). Popularity is the number of units sold in paid orders.
  The filters are one bar above the products.
- A product with a discount shows a countdown to the end of the discount ("Ends in 6 days and 03:12:45"),
  on the product cards, the product page, the cart and the payment page.
- Product page with pictures, description, specifications, price and stock. A product can have several
  pictures (table `ProductImages`); the customer moves between them with the arrows or the small pictures.
- **Add to Cart** and **Buy Now** for products in stock; **Out of Stock** label otherwise.
- Cart: product, quantity, unit price, discount and total. Quantities can be changed and items removed.
  A guest can fill a cart; after the login the cart moves to the customer's account.
- Checkout only after login, with the final total and a **Confirm Payment** button.
- "My orders": the customer's own orders and their status. The order page shows the four steps
  of an order, marks where the order is now and explains what happens next.

### Language and currency
Two switches in the header, on every page:

- **EN / עב** – English or Hebrew. In Hebrew the whole page is written from right to left.
  Product names, descriptions and specifications are product data and stay in English;
  they are marked so that English names, numbers and prices stay in one piece inside a Hebrew sentence.
- **$ / ₪** – US dollar or Israeli shekel. The prices in the database are in dollars. The shekel price is
  calculated with the fixed rate `Shop:UsdToIlsRate` in `appsettings.json` (a sample rate, not a live one).
  Orders are saved in dollars; the checkout compares totals in dollars.

The choice is saved in the session (`SettingsController`). All texts go through `Services/SiteText.cs`:
`Text.T("...")` returns the Hebrew text from `Data/HebrewTexts.cs`, and `Text.Price(...)` writes a price
in the chosen currency. The AI assistant answers in the chosen language. It gets every price in both
currencies, so "up to 600 shekels" and "under 200 dollars" are both understood, whatever the display currency is.

### Administrator
- Products: add, edit, hide / show, remove, add stock, set a discount. The price can be typed in dollars
  or in shekels (the shop saves it in dollars).
  A removed product disappears from the shop, and the orders that contain it stay as they were.
- Discounts have a first and a last day and last at most 7 days, counting both days. A discount whose
  last day is in the past is rejected. The regular price is shown crossed out.
- Categories: add, rename, delete (only a category without products).
- Orders: list, details, status **Pending → Processing → Shipped → Delivered**.
- Customers: list, and the order history of each customer.
- Wrong input is rejected with a message: empty fields, a price that is not positive, negative stock,
  a discount that is not lower than the price or longer than 7 days, a file that is not a picture.

### AI assistant
The round **AI** button sits at the bottom corner of every page and can be dragged anywhere on the page.

1. The browser sends the question to the shop's own server (`POST /Assistant/Ask`, JSON).
2. The server reads the visible products from the database and sends them, with the question,
   to the AI service. The API key is added on the server and never reaches the browser.
   The server also sends numbers that it counts itself (how many products, the best seller, the most searched
   product, the biggest discount, the cheapest and the most expensive product of every category, the time
   that is left for every discount), the date and the time, the visitor's cart and last orders
   (shop data only: no name, no email, no payment details) and the previous question and answer.
3. The AI answers with a short text and the IDs of the products it chose.
4. The server checks every ID against the database and builds the reply from **database values**:
   name, price, stock, picture and specifications. A product that is hidden, removed or unknown is dropped.

Rules that the server enforces:
- at most 3 recommended products, all of them in stock;
- a comparison of two products is shown as a table; a specification that one product does not have
  is shown as "Not available";
- when the question has a budget, the server checks the recommended products against it with the
  database prices, in the currency of the question;
- when nothing fits, the customer gets a clear "no suitable products" answer;
- a topic the shop has no data about (delivery, returns, warranty) gets "this information is not available";
- the assistant can only read: it has no way to change prices, stock or orders;
- a question is at most 300 characters, and one visitor can ask at most 10 questions a minute (status `429` after that).

Example questions: *Laptop under $800 with 16 GB RAM* · *Compare Sony WH-1000XM5 and Sony WH-1000XM4* ·
*Is the PlayStation 5 in stock?* · *Is the Sony WH-1000XM5 water resistant?* · *What is the best seller?* ·
*How much time is left for the JBL Flip 6 deal?* · *A case for the Galaxy S24 Ultra* · *What is in my cart?* ·
*Where is my order?* · *Headphones up to 600 shekels*

---

## 4. Buying rules

- At checkout the server reads prices and stock again from the database. It never trusts a price or a
  total that arrives from the browser.
- If the total changed since the page was shown (for example a discount ended), the customer sees the
  new total and confirms again before paying.
- **Last unit, two customers:** the stock is reduced with one conditional SQL statement inside a transaction
  (`UPDATE ... SET StockQuantity = StockQuantity - n WHERE StockQuantity >= n`). Only one customer succeeds.
  The other one gets a clear message and is not charged. When the two confirmations arrive at the same moment, it is
  *"Another customer has just bought …, and there is not enough stock left. You were not charged."*
  When the second confirmation arrives after the first one was finished, the stock check before the payment answers
  *"Checkout was not possible. … is out of stock."*
  The product stays in that customer's cart, marked in red, and the Checkout button is blocked until the
  quantity is fixed or the item is removed.
- The database itself also refuses a negative stock (check constraint).
- **Double click / refresh:** every checkout page carries a unique checkout identifier, saved with the order
  under a unique index. Sending the same confirmation again shows the existing order; it never creates a
  second order and never reduces the stock twice.
- A failed payment creates no order and does not change the stock.

---

## 5. Demonstrations for the presentation

**Network tab (DevTools → Network).** Ask the assistant a question and open the request `Ask`:
method `POST`, status `200`, request and response in JSON, the session cookie and the anti-forgery header.
There is no request from the browser to the AI service and no API key anywhere in the browser.

**AI failure.** Start the site with an address that does not answer:

```
dotnet run --launch-profile https -- --Ai:BaseUrl "https://localhost:9/"
```

The chat shows "The assistant is not available right now. You can keep using the shop as usual."
(status `502`), and the catalog, cart and checkout keep working. The reason is written to the server log.

**Status codes.** `200` pages · `302` after a form (Post/Redirect/Get) and when a guest opens a protected
page · `400` wrong input to the assistant or a missing anti-forgery token · `403` a customer opens an admin
page or another customer's order · `404` unknown page or product · `429` too many questions to the assistant · `502 / 503 / 504` AI service problems.

**Last unit.** Three products in each of the six device categories have exactly 1 unit in stock (for example *Samsung Galaxy Z Fold5*,
*Sony WF-1000XM5*, *Nintendo Switch OLED Model*); the catalog shows "In stock · 1 unit available" on them. Log in as two customers in two browsers
(one of them in a private window), open the checkout in both and confirm one after the other.
The second customer reads "Checkout was not possible. … is out of stock." and no order is created.

**Sessions and cookies.** The login and the guest cart use the session cookie `.AspNetCore.Session`
(HttpOnly). All pages are served over HTTPS; HTTP requests are redirected.

---

## 6. Folder structure

```
OnlineShop.sln
README.md
OnlineShop/
  Program.cs              start-up: services, database, session, routing
  appsettings.json        connection string and AI settings (no key)
  Controllers/            one controller per area of the site
    Home, Products, Account, Cart, Checkout, Orders, Assistant
    AdminProducts, AdminCategories, AdminOrders, AdminCustomers
    Settings              the language and currency switches
    BaseController        things all controllers share
  Models/                 database entities: Role, User, Category, Product, Cart, Order
  ViewModel/              classes that carry data between a controller and its view
  Data/                   ShopDbContext (EF Core), DbSeeder (sample data), HebrewTexts (the Hebrew dictionary)
  Services/               CartService, AiService (the call to the external AI API),
                          SiteText (language, currency, prices and dates)
  Filters/                RequireRole – server-side permission check
  Views/                  Razor pages, one folder per controller, Shared/ for the layout and partial views
  wwwroot/
    css/site.css          all the styles of the site
    js/site.js            small page behaviour
    js/assistant.js       the chat window
    images/products/      product pictures ("name.jpg" is the first picture, "name-2.jpg" and on are more pictures)
    fonts/                the Rubik font (English and Hebrew)
    lib/bootstrap/        Bootstrap 5
```

---

## 7. Notes

- **Sample data.** 58 products in 9 categories, 4 users and 4 past orders. Prices and stock quantities
  are sample values. The sample discounts start the day before the database is created and end 5 days
  after it (7 days, counting the first and the last day); delete `shop.db` to get fresh ones.
- **Pictures and specifications.** Official manufacturer product pictures and data sheets from the
  Open Icecat catalog (https://icecat.biz), used here for a student project only.
- **Design.** One font (Rubik, open license SIL OFL, files in `wwwroot/fonts`), a header with two rows,
  yellow "shelf label" tags for discounts, and a soft fade between pages (CSS view transitions,
  in browsers that support them). All the styles are in `wwwroot/css/site.css`.
- **Payment.** A simulation. The card number and the security code are checked and then forgotten;
  they are not written to the database, to the session or back to the page.
- **AI model.** The address, the model name and the timeout are in the `Ai` section of `appsettings.json`.
  The service is called through its OpenAI-compatible `chat/completions` endpoint.
