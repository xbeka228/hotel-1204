using Microsoft.AspNetCore.Mvc;
using HotelApp.Data;
using HotelApp.Models;

namespace HotelApp.Controllers
{
    public class GuestPortalController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Конструктор для доступа к базе (нужен для SendRequest)
        public GuestPortalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Главная витрина: 3 класса номеров
        public IActionResult Catalog()
        {
            return View();
        }

        // 2. Подробное описание выбранного класса (с ГАЛЕРЕЕЙ)
        public IActionResult Details(string type)
        {
            if (string.IsNullOrEmpty(type)) return RedirectToAction("Catalog");
            
            ViewBag.Type = type;
            return View();
        }

        // 3. Форма бронирования (ввод данных)
        public IActionResult Book(string type)
        {
            if (string.IsNullOrEmpty(type)) return RedirectToAction("Catalog");

            ViewBag.Type = type;
            return View();
        }

        // 4. Обработка заявки (Сохранение в базу)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(string fullName, string phone, string type)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone))
            {
                TempData["Error"] = "Пожалуйста, заполните все поля.";
                return RedirectToAction("Book", new { type = type });
            }

            var newRequest = new BookingRequest
            {
                GuestName = fullName,
                PhoneNumber = phone,
                RoomType = type ?? "Standard",
                CreatedAt = DateTime.Now,
                IsProcessed = false
            };

            _context.BookingRequests.Add(newRequest);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Спасибо, {fullName}! Ваша заявка на класс '{type}' принята и проходит проверку. Менеджер скоро свяжется с вами.";
            return RedirectToAction("Catalog");
        }
    }
}