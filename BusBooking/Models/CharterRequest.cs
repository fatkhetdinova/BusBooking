using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusBooking.Models
{
    public class CharterRequest
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Ваше имя")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Откуда")]
        public string DepartureCity { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Куда")]
        public string ArrivalCity { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Дата поездки")]

        [DataType(DataType.Date)]
        public DateTime TripDate { get; set; }


        [Required]
        [Display(Name = "Количество часов")]
        [Range(1, 24)]
        public int HoursCount { get; set; } = 4;

        [Display(Name = "Количество пассажиров")]
        [Range(1, 55)]
        public int PassengerCount { get; set; } = 1;

        [Display(Name = "Тип транспорта")]
        public string? VehicleType { get; set; }

        [Display(Name = "Дополнительные пожелания")]
        public string? Requests { get; set; }

        [Display(Name = "Детское кресло")]
        public bool HasChildSeat { get; set; }

        [Display(Name = "Перевозка животных")]
        public bool HasAnimal { get; set; }

        [Display(Name = "Статус заявки")]
        public string Status { get; set; } = "New";

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Комментарий диспетчера")]
        public string? DispatcherComment { get; set; }

        [Display(Name = "Назначенный автобус")]
        public int? AssignedBusId { get; set; }

        [Display(Name = "Стоимость")]
        public decimal? Price { get; set; }

        [ForeignKey("AssignedBusId")]
        public Bus? AssignedBus { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}