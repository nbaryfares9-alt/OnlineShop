using Microsoft.AspNetCore.Mvc;
using OnlineShop.Data;

namespace OnlineShop.Controllers
{
    // The two switches in the header: language (English / Hebrew) and currency (dollar / shekel).
    // The choice is saved in the session, and the visitor goes back to the page he or she was on.
    public class SettingsController : BaseController
    {
        public SettingsController(ShopDbContext db) : base(db)
        {
        }

        // POST: /Settings/Language
        [HttpPost]
        public IActionResult Language(string language, string? returnUrl)
        {
            HttpContext.Session.SetString("Language", language == "he" ? "he" : "en");
            return BackTo(returnUrl);
        }

        // POST: /Settings/Currency
        [HttpPost]
        public IActionResult Currency(string currency, string? returnUrl)
        {
            HttpContext.Session.SetString("Currency", currency == "ILS" ? "ILS" : "USD");
            return BackTo(returnUrl);
        }

        // Only an address inside this site is accepted
        private IActionResult BackTo(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
