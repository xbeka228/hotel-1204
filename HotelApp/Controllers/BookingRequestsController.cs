using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelApp.Data;
using HotelApp.Models;

namespace HotelApp.Controllers
{
    public class BookingRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех заявок
        public async Task<IActionResult> Index()
        {
            var requests = await _context.BookingRequests
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(requests);
        }

        // Кнопка "Оформить": передает данные в Bookings/Create
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.BookingRequests.FindAsync(id);
            if (request == null) return RedirectToAction(nameof(Index));

            // Передаем данные через Query Strings (параметры URL)
            return RedirectToAction("Create", "Bookings", new 
            { 
                guestName = request.GuestName, 
                phone = request.PhoneNumber, 
                roomType = request.RoomType,
                requestId = request.Id 
            });
        }

        // Удаление заявки
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.BookingRequests.FindAsync(id);
            if (request != null)
            {
                _context.BookingRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}