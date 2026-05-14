using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelApp.Data;
using HotelApp.Models;

namespace HotelApp.Controllers
{
    public class GuestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GuestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех гостей
        public async Task<IActionResult> Index()
        {
            var guests = await _context.Guests.ToListAsync();
            return View(guests);
        }

        // Подробная информация о госте
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var guest = await _context.Guests
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (guest == null) return NotFound();

            return View(guest);
        }

        // Страница подтверждения удаления (GET: Guests/Delete/5)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var guest = await _context.Guests
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (guest == null) return NotFound();

            return View(guest);
        }

        // Само действие удаления (POST: Guests/Delete/5)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var guest = await _context.Guests.FindAsync(id);
            if (guest != null)
            {
                // Перед удалением гостя удаляем все его бронирования
                var relatedBookings = _context.Bookings.Where(b => b.GuestId == id);
                
                // Освобождаем комнаты, которые занимал этот гость
                foreach (var booking in relatedBookings)
                {
                    var room = await _context.Rooms.FindAsync(booking.RoomId);
                    if (room != null) room.IsOccupied = false;
                }

                _context.Bookings.RemoveRange(relatedBookings);
                _context.Guests.Remove(guest);
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}