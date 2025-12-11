using Microsoft.AspNetCore.Mvc.Filters;

namespace TonNamespace.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var theme = context.HttpContext.Request.Cookies["theme"];
            context.HttpContext.Items["Theme"] = !string.IsNullOrEmpty(theme)
                ? theme
                : "light";
        }
    }
}