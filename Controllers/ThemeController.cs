using Microsoft.AspNetCore.Mvc;

namespace TonNamespace.Controllers
{
    public class ThemeController : Controller
    {
        public IActionResult Toggle()
        {
            var current = Request.Cookies["theme"] ?? "light";
            var newTheme = current == "light" ? "dark" : "light";

            Response.Cookies.Append("theme", newTheme, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });

            return RedirectToReferer();
        }

        private IActionResult RedirectToReferer()
        {
            var referer = Request.Headers["Referer"].ToString();
            return !string.IsNullOrEmpty(referer)
                ? Redirect(referer)
                : RedirectToAction("Index", "Home");
        }
    }
}