using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        // Связь с таблицей номеров
        [Required]
        [Display(Name = "Номер")]
        public int RoomId { get; set; }
        
        [ForeignKey("RoomId")]
        public Room? Room { get; set; }

        // Связь с таблицей гостей
        [Required]
        [Display(Name = "Гость")]
        public int GuestId { get; set; }
        
        [ForeignKey("GuestId")]
        public Guest? Guest { get; set; }

        [Required]
        [Display(Name = "Дата заезда")]
        [DataType(DataType.Date)]
        public DateTime CheckIn { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Дата выезда")]
        [DataType(DataType.Date)]
        public DateTime CheckOut { get; set; } = DateTime.Now.AddDays(1);

        [Display(Name = "Итоговая цена")]
        public decimal TotalPrice { get; set; }

        // ТА САМАЯ ГАЛОЧКА ДЛЯ АДМИНА
        [Display(Name = "Статус заселения")]
        public bool IsCheckedIn { get; set; } // false - бронь, true - гость приехал (заселился)
    }
}