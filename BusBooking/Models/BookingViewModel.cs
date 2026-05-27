namespace BusBooking.Models
{
    public class BookingViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string IndividualRequests { get; set; } = string.Empty;
        public bool HasChildSeat { get; set; }
        public bool HasAnimal { get; set; }
        public bool HasBigLuggage { get; set; }
        public bool NeedIntermediateStop { get; set; }
        public bool IsComfortClass { get; set; }
        public string StopRequest { get; set; } = string.Empty;
    }
}