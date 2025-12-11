using Microsoft.AspNetCore.Mvc;
public class LoginController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(string username, string password)
    {
        if (username == "admin" && password == "admin")
        {
            HttpContext.Session.SetString("user", username);
            return RedirectToAction("Index", "Todo");
        }

        ViewBag.Error = "Nom d'utilisateur ou mot de passe incorrect.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}
