using System.ComponentModel.DataAnnotations;
using FlightMicroservice.Model;
using RegisterLogin.Data;

namespace BookingMicroservice.Model
{
    public class Booking
    {


        public int BookingId { get; set; } 

        [Required(ErrorMessage = "Flight ID is required.")]
        public int FlightId { get; set; } // Flight ID (foreign key)

        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; } // User ID (foreign key, from Identity)

        [Required(ErrorMessage = "Seat number is required.")]
        [StringLength(5, ErrorMessage = "Seat number cannot exceed 5 characters.")]
        public string SeatNumber { get; set; } 

        public bool IsCheckedIn { get; set; } 

        [Range(0.01, double.MaxValue, ErrorMessage = "Fare amount must be greater than zero.")]
        public float FareAmount { get; set; } 

   
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } 

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; }  

    }
}
