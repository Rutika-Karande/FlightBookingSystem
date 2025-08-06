using System.ComponentModel.DataAnnotations;

namespace CheckInMicroservice.Model
{
    public class CheckIn
    {
        public int CheckinId { get; set; }  // Unique Check-in ID

        [Required]
        public int BookingId { get; set; } // Booking ID (Foreign Key)

        [Required]
        public string SeatNumber { get; set; }

        public bool IsCheckedIn { get; set; }  

    }
}
