using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusBooking.Models
{
    public class BusSeat
    {
        public int Id { get; set; }

        [Required]
        public int BusId { get; set; }

        [Required]
        [Display(Name = "Номер места")]
        public int SeatNumber { get; set; }

        [Display(Name = "Ряд")]
        public int SeatRow { get; set; }

        [Display(Name = "Колонка")]
        public int SeatColumn { get; set; }

        [Display(Name = "Тип места")]
        public string SeatType { get; set; } = "Обычное";

        [Display(Name = "У окна")]
        public bool IsNearWindow { get; set; }

        [Display(Name = "У прохода")]
        public bool IsNearAisle { get; set; }

        [ForeignKey("BusId")]
        public Bus Bus { get; set; } = null!;
    }
}