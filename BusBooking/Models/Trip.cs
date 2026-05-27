using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusBooking.Models
{
    public class Trip
    {
        public int Id { get; set; }

        [Required]
        public int RouteId { get; set; }

        [Required]
        public int BusId { get; set; }

        [Required]
        [Display(Name = "Дата и время отправления")]
        public DateTime DepartureTime { get; set; }

        [Required]
        [Display(Name = "Дата и время прибытия")]
        public DateTime ArrivalTime { get; set; }

        [Display(Name = "Имя водителя")]
        public string DriverName { get; set; } = string.Empty;

        [Required]
        [Range(0, 100000)]
        [Display(Name = "Стоимость билета")]
        public decimal Price { get; set; }

        [Display(Name = "Доступные места")]
        public int AvailableSeats { get; set; }

        [ForeignKey("RouteId")]
        public TransportRoute Route { get; set; } = null!;

        [ForeignKey("BusId")]
        public Bus Bus { get; set; } = null!;

        public ICollection<TripSeat> TripSeats { get; set; } = new List<TripSeat>();

  
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

 
        [Display(Name = "Чартерный рейс")]
        public bool IsCharter { get; set; } = false;

        [Display(Name = "ID заявки на аренду")]
        public int? CharterRequestId { get; set; }

        [ForeignKey("CharterRequestId")]
        public CharterRequest? CharterRequest { get; set; }
    }
}