namespace CheckInMicroservice.Model
{
    public class BookingDetails
    {
        public int BookingId { get; set; }
        public string SeatNumber { get; set; }
        public bool IsCheckedIn { get; set; }
    }
}
