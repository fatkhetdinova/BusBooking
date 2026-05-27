using System.ComponentModel.DataAnnotations;

namespace BusBooking.Models
{
    public class Bus
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите модель автобуса")]
        [Display(Name = "Модель автобуса")]
        public string Model { get; set; } = string.Empty;  
        [Required(ErrorMessage = "Введите госномер")]
        [Display(Name = "Государственный номер")]
        public string RegistrationNumber { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Укажите количество мест")]
        [Range(10, 60, ErrorMessage = "Количество мест от 10 до 60")]
        [Display(Name = "Количество мест")]
        public int TotalSeats { get; set; }

        [Display(Name = "Кондиционер")]
        public bool HasAirConditioning { get; set; }

        [Display(Name = "Туалет")]
        public bool HasWC { get; set; }

        [Display(Name = "Телевизор")]
        public bool HasTV { get; set; }

    }
}