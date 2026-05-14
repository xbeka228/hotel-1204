using Microsoft.EntityFrameworkCore;
using HotelApp.Models;

namespace HotelApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        // Новая таблица для заявок от гостей
        public DbSet<BookingRequest> BookingRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // АВТОМАТИЧЕСКОЕ ЗАПОЛНЕНИЕ НОМЕРОВ (100-420)
            var rooms = new List<Room>();
            int idCounter = 1;

            for (int floor = 1; floor <= 4; floor++)
            {
                for (int num = 0; num <= 20; num++)
                {
                    int roomNum = (floor * 100) + num;
                    
                    // Распределяем типы: 0-10 Standard, 11-15 Comfort, 16-20 Luxe
                    RoomType type = RoomType.Standard;
                    decimal price = 15000;

                    if (num > 10 && num <= 15) { type = RoomType.Comfort; price = 25000; }
                    else if (num > 15) { type = RoomType.Luxe; price = 45000; }

                    rooms.Add(new Room 
                    { 
                        Id = idCounter++, 
                        RoomNumber = roomNum.ToString(), 
                        Type = type, 
                        PricePerNight = price, 
                        IsOccupied = false 
                    });
                }
            }
            modelBuilder.Entity<Room>().HasData(rooms);
        }
    }
}