using Microsoft.AspNetCore.Mvc;

namespace TodoSession.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username)
        {
            if (string.IsNullOrEmpty(username))
                return View();

            // Enregistrer nom user dans session
            HttpContext.Session.SetString("user", username);

            return RedirectToAction("Index", "Todo");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            return RedirectToAction("Login");
        }
    }
}
