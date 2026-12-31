using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using OnlineShop.Data;
using OnlineShop.Services;

namespace OnlineShop.Controllers
{
    // Things that all the controllers of the shop need: the database and the logged-in user
    public class BaseController : Controller
    {
        protected readonly ShopDbContext _db;

        public BaseController(ShopDbContext db)
        {
            _db = db;
        }

        // The values were saved in the session by AccountController when the user logged in
        protected int? CurrentUserId
        {
            get { return HttpContext.Session.GetInt32("UserId"); }
        }

        protected string? CurrentRole
        {
            get { return HttpContext.Session.GetString("Role"); }
        }

        // The language and the currency of the visitor: Text.T("...") translates, Text.Price(...) writes a price
        protected SiteText Text
        {
            get { return HttpContext.RequestServices.GetRequiredService<SiteText>(); }
        }

        // Runs after every action. In Hebrew, the validation messages (they are written in English
        // in the ViewModel classes) are replaced by their translation before the view shows them.
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (Text.IsHebrew)
            {
                foreach (ModelStateEntry entry in ModelState.Values)
                {
                    List<string> messages = entry.Errors.Select(e => e.ErrorMessage).ToList();
                    entry.Errors.Clear();

                    foreach (string message in messages)
                    {
                        // "The value 'abc' is not valid for Price." is written by ASP.NET itself
                        entry.Errors.Add(message.StartsWith("The value ") ? Text.T("This value is not valid.") : Text.T(message));
                    }
                }
            }

            // The second row of the header has a link to every category (Views/Shared/_Layout.cshtml)
            if (context.Result is ViewResult)
            {
                ViewBag.MenuCategories = _db.Categories.OrderBy(c => c.Name).ToList();
            }

            // The browser does not keep a copy of the page. So "Back" asks the server again,
            // and a one-time message (or an old cart) is not shown a second time.
            Response.Headers["Cache-Control"] = "no-store";

            base.OnActionExecuted(context);
        }

        // Shows a page with status code 404 and an explanation
        protected IActionResult NotFoundPage(string message)
        {
            Response.StatusCode = 404;
            ViewBag.Message = message;
            return View("NotFound");
        }

        // Shows a page with status code 403
        protected IActionResult AccessDeniedPage()
        {
            Response.StatusCode = 403;
            return View("AccessDenied");
        }
    }
}
