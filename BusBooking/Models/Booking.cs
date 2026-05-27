using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int TripId { get; set; }

        public int? TripSeatId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "New";

        [Display(Name = "Особые пожелания")]
        public string? IndividualRequests { get; set; }

        [Display(Name = "Детское кресло")]
        public bool HasChildSeat { get; set; }

        [Display(Name = "Перевозка животных")]
        public bool HasAnimal { get; set; }

        [Display(Name = "Крупный багаж")]
        public bool HasBigLuggage { get; set; }

        [Display(Name = "Остановка в промежуточном пункте")]
        public bool NeedIntermediateStop { get; set; }

        [Display(Name = "Комфорт-класс")]
        public bool IsComfortClass { get; set; }

        [Display(Name = "Желаемая остановка")]
        public string? StopRequest { get; set; }

        [Required]
        [Display(Name = "ФИО")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [ForeignKey("TripId")]
        public Trip Trip { get; set; } = null!;

        [ForeignKey("TripSeatId")]
        public TripSeat? TripSeat { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
    }
}