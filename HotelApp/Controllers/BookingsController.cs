using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelApp.Data;
using HotelApp.Models;

namespace HotelApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех бронирований
        public async Task<IActionResult> Index()
        {
            var bookings = _context.Bookings.Include(b => b.Guest).Include(b => b.Room);
            return View(await bookings.ToListAsync());
        }

        // Детали бронирования (Инфо)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // Создание (GET) - сюда приходят данные из заявки
        public async Task<IActionResult> Create(string guestName, string phone, string roomType, int? requestId)
        {
            int? selectedGuestId = null;

            if (!string.IsNullOrEmpty(guestName) && !string.IsNullOrEmpty(phone))
            {
                var existingGuest = await _context.Guests.FirstOrDefaultAsync(g => g.PhoneNumber == phone);
                if (existingGuest == null)
                {
                    var newGuest = new Guest { FullName = guestName, PhoneNumber = phone, DocumentId = "000000000000" };
                    _context.Guests.Add(newGuest);
                    await _context.SaveChangesAsync();
                    selectedGuestId = newGuest.Id;
                }
                else { selectedGuestId = existingGuest.Id; }
            }

            var roomsQuery = _context.Rooms.Where(r => !r.IsOccupied);
            if (!string.IsNullOrEmpty(roomType))
            {
                roomsQuery = roomsQuery.Where(r => r.Type.ToString() == roomType);
            }

            var roomList = await roomsQuery.Select(r => new { 
                Id = r.Id, 
                Display = $"№{r.RoomNumber} — {r.Type} ({r.PricePerNight:N0} ₸)" 
            }).ToListAsync();

            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "FullName", selectedGuestId);
            ViewData["RoomId"] = new SelectList(roomList, "Id", "Display");
            
            // Передаем ID заявки в скрытое поле формы
            ViewBag.RequestId = requestId;

            return View();
        }

        // Создание (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoomId,GuestId,CheckIn,CheckOut")] Booking booking, int? RequestIdFromForm)
        {
            var room = await _context.Rooms.FindAsync(booking.RoomId);
            if (room != null)
            {
                int days = (booking.CheckOut - booking.CheckIn).Days;
                if (days <= 0) days = 1;

                booking.TotalPrice = room.PricePerNight * days;
                room.IsOccupied = true;

                _context.Add(booking);

                // ВАЖНО: Удаляем заявку, чтобы гость исчез из списка "Заявки"
                if (RequestIdFromForm.HasValue)
                {
                    var request = await _context.BookingRequests.FindAsync(RequestIdFromForm.Value);
                    if (request != null) _context.BookingRequests.Remove(request);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }

        // Изменение (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "FullName", booking.GuestId);
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "RoomNumber", booking.RoomId);
            return View(booking);
        }

        // Удаление (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        // Удаление (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                // Освобождаем номер перед удалением брони
                var room = await _context.Rooms.FindAsync(booking.RoomId);
                if (room != null) room.IsOccupied = false;

                _context.Bookings.Remove(booking);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}