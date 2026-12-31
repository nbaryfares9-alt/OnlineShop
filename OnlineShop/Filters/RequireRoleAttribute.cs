using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineShop.Filters
{
    // Written above a controller or an action: [RequireRole(Roles.Admin)] or [RequireRole(Roles.Customer)].
    // The check runs on the server before the action, so typing an address by hand does not get around it.
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public RequireRoleAttribute(string role)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            HttpContext http = context.HttpContext;
            string? currentRole = http.Session.GetString("Role");

            if (currentRole == null)
            {
                // Not logged in: go to the login page, and come back here after the login
                string returnUrl = http.Request.Path + http.Request.QueryString;
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
            }
            else if (currentRole != _role)
            {
                // Logged in, but with the other role: status code 403 (Forbidden)
                http.Response.StatusCode = 403;
                context.Result = new ViewResult { ViewName = "AccessDenied" };
            }
        }
    }
}
