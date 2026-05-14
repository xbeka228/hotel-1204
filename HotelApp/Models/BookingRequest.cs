using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models
{
    public class BookingRequest
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "ФИО Гостя")]
        public string GuestName { get; set; } = string.Empty;

        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Класс номера")]
        public string RoomType { get; set; } = string.Empty;

        [Display(Name = "Дата заявки")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Статус")]
        public bool IsProcessed { get; set; } = false; // Просмотрено админом или нет
    }
}