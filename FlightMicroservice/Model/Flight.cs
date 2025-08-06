using System.ComponentModel.DataAnnotations;

namespace FlightMicroservice.Model
{
    public class Flight
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Flight Number is required.")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "Flight Number must be between 3 and 10 characters.")]

        public string FlightNumber { get; set; } 

        [Required(ErrorMessage = "Departure location is required.")]
        public string From { get; set; } 

        [Required(ErrorMessage = "Arrival location is required.")]
        public string To { get; set; } 

        [Required(ErrorMessage = "Flight Date is required.")]

        public DateTime Date { get; set; } 

        [Range(1, 50, ErrorMessage = "Total seats must be between 1 and 50.")]
        public int TotalSeats { get; set; }

        [Range(0, 50, ErrorMessage = "Available seats must be between 0 and 50.")]
        public int SeatsAvailable { get; set; }

        public float DefaultFareAmount { get; set; } = 100.00f;
    }
}
