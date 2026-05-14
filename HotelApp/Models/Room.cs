using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models
{
    public enum RoomType { Standard, Comfort, Luxe, President }

    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "№ Номера")]
        public string RoomNumber { get; set; }

        [Required]
        [Display(Name = "Категория")]
        public RoomType Type { get; set; }

        [Required]
        [Display(Name = "Цена за сутки")]
        public decimal PricePerNight { get; set; }

        [Display(Name = "Статус")]
        public bool IsOccupied { get; set; }
    }
}