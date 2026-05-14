using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models
{
    public class Guest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите полное ФИО")]
        [Display(Name = "ФИО Гостя")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "ИИН обязателен")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "ИИН должен содержать ровно 12 цифр")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "ИИН должен состоять только из цифр")]
        [Display(Name = "ИИН (12 цифр)")]
        public string DocumentId { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Введите 10 цифр номера (без +7 или 8)")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Телефон должен содержать только цифры")]
        [Display(Name = "Телефон (7xx...)")]
        public string PhoneNumber { get; set; }
    }
}