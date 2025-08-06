namespace BookingMicroservice.Model
{
    public class BookingRequest
    {
        public string UserId { get; set; } 
        public int FlightId { get; set; } 
        public string FirstName { get; set; } 
        public string LastName { get; set; }  
     
    }
}
