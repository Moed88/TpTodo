using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;

public class LogFilter : ActionFilterAttribute
{
    private static readonly object _lock = new object();

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.Session.GetString("user") ?? "Anonymous";
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "";
        var action = context.RouteData.Values["action"]?.ToString() ?? "";
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        string line = $"{now} | {user} | {controller} | {action}";

        lock (_lock)
        {
            File.AppendAllText("logs.txt", line + Environment.NewLine);
        }
    }
}
