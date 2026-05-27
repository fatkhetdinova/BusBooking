using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BusBooking.Models
{
    public class TripSeat
    {
        public int Id { get; set; }

        [Required]
        public int TripId { get; set; }

        [Required]
        public int SeatNumber { get; set; }

        [Required]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Комфорт-класс")]
        public bool IsComfortClass { get; set; }

        [ForeignKey("TripId")]
        public Trip Trip { get; set; } = null!;

        public Booking? Booking { get; set; }
    }
}