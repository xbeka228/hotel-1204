using Microsoft.AspNetCore.Mvc;

namespace HotelApp.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "123")
            {
                return RedirectToAction("Index", "BookingRequests");
            }

            var lang = Request.Cookies["lang"] ?? "ru";
            ViewBag.Error = lang == "kz" ? "Қате логин немесе құпия сөз!" : "Неверный логин или пароль!";
            return View();
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}