using System.ComponentModel.DataAnnotations;
namespace BusBooking.Models
{
    public class TransportRoute
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название маршрута")]
        [Display(Name = "Название маршрута")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите город отправления")]
        [Display(Name = "Город отправления")]
        public string DepartureCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите город прибытия")]
        [Display(Name = "Город прибытия")]
        public string ArrivalCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите базовую стоимость")]
        [Range(0, 100000, ErrorMessage = "Стоимость должна быть от 0 до 100000")]
        [Display(Name = "Базовая стоимость")]
        public decimal BasePrice { get; set; }

        [Display(Name = "Время в пути (часов)")]
        [Range(0.5, 48, ErrorMessage = "Время в пути от 0.5 до 48 часов")]
        public double TravelTimeHours { get; set; }


        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}