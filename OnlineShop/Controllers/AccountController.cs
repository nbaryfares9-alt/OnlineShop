using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.ViewModel;

namespace OnlineShop.Controllers
{
    public class AccountController : BaseController
    {
        private readonly CartService _cart;

        // Turns a password into a hash, and checks a password against a hash
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public AccountController(ShopDbContext db, CartService cart) : base(db)
        {
            _cart = cart;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            string email = (model.Email ?? "").Trim().ToLower();

            string fullName = (model.FullName ?? "").Trim();

            // No two accounts with the same email or with the same user name
            if (ModelState.IsValid && _db.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("Email", "An account with this email already exists");
            }

            if (ModelState.IsValid && _db.Users.Any(u => u.FullName.ToLower() == fullName.ToLower()))
            {
                ModelState.AddModelError("FullName", "An account with this user name already exists");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // A visitor can register only as a customer
            Role customerRole = _db.Roles.First(r => r.Name == Roles.Customer);

            User user = new User
            {
                FullName = fullName,
                Email = email,
                RoleId = customerRole.Id,
                RegisteredAt = DateTime.Now
            };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);

            _db.Users.Add(user);
            _db.SaveChanges();

            // The new customer is not logged in yet: he or she logs in on the login page.
            // The email is already filled in there.
            TempData["Success"] = Text.T("Your account was created, {0}. Log in to start shopping.", user.FullName);
            TempData["NewEmail"] = user.Email;

            // Remembered until the first login, which opens with a welcome celebration
            HttpContext.Session.SetString("NewCustomerEmail", user.Email);
            return RedirectToAction("Login");
        }

        // GET: /Account/IsTaken?field=FullName&value=fares
        // The register page asks this while the visitor types (wwwroot/js/site.js).
        // The answer is JSON: true when another account already has this user name or this email.
        [HttpGet]
        public IActionResult IsTaken(string? field, string? value)
        {
            string text = (value ?? "").Trim().ToLower();

            if (field == "Email")
            {
                return Json(_db.Users.Any(u => u.Email == text));
            }

            return Json(_db.Users.Any(u => u.FullName.ToLower() == text));
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl,
                Email = TempData["NewEmail"] as string ?? ""     // filled only right after a registration
            });
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLower();
            // The role is read together with the user (it is a row of the Roles table)
            User? user = _db.Users.Include(u => u.Role).FirstOrDefault(u => u.Email == email);

            // The same message for a wrong email and for a wrong password,
            // so the page does not tell which emails are registered
            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Wrong email or password");
                return View(model);
            }

            // The first login after a registration: a celebration instead of the usual small message
            bool firstLogin = HttpContext.Session.GetString("NewCustomerEmail") == user.Email;

            SignIn(user);

            if (firstLogin)
            {
                TempData["Celebrate"] = user.FullName;
            }
            else
            {
                TempData["Success"] = Text.T("Welcome, {0}!", user.FullName);
            }

            string role = user.Role!.Name;

            // Back to the page the user wanted, but only when it is a page of this site
            if (role == Roles.Customer && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl!);
            }

            if (role == Roles.Admin)
            {
                return RedirectToAction("Index", "AdminProducts");
            }

            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout   (POST, because it changes the state on the server)
        [HttpPost]
        public IActionResult Logout()
        {
            ClearSession();
            return RedirectToAction("Index", "Home");
        }

        // Empties the session, but keeps the language and the currency the visitor chose
        private void ClearSession()
        {
            string? language = HttpContext.Session.GetString("Language");
            string? currency = HttpContext.Session.GetString("Currency");

            HttpContext.Session.Clear();

            if (language != null)
            {
                HttpContext.Session.SetString("Language", language);
            }

            if (currency != null)
            {
                HttpContext.Session.SetString("Currency", currency);
            }
        }

        // Saves the user in the session. From now on every request of this browser belongs to the user.
        private void SignIn(User user)
        {
            // The products a guest put in the cart before the login move to the customer's own cart
            int? guestCartId = HttpContext.Session.GetInt32("CartId");

            ClearSession();
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role!.Name);

            if (user.Role.Name == Roles.Customer)
            {
                _cart.MoveGuestCartToCustomer(guestCartId, user.Id);
            }
        }
    }
}
