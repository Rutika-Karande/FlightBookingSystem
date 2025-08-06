
using BookingMicroservice.Data;
using BookingMicroservice.Model;
using BookingMicroservice.Repository;
using FlightMicroservice.Data;
using FlightMicroservice.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegisterLogin.Data;

namespace BookingMicroservice.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {


        private readonly IBookingRepository _bookingRepository;
        private readonly FlightDbContext _flightDbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _userDbContext; 

        public BookingController(
            IBookingRepository bookingRepository,
            FlightDbContext flightDbContext,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext userDbContext)
        {
            _bookingRepository = bookingRepository;
            _flightDbContext = flightDbContext;
            _userManager = userManager;
            _userDbContext = userDbContext;
        }

        [HttpPost("BookFlight")]
        public async Task<IActionResult> BookFlight([FromBody] BookingRequest bookingRequest)
        {
            if (bookingRequest == null)
            {
                return BadRequest("Booking data is invalid.");
            }

           
            var userExists = await _userDbContext.Users.AnyAsync(u => u.Id == bookingRequest.UserId);
            if (!userExists)
            {
                return NotFound("User not found in the database.");
            }

          
            var flight = await _flightDbContext.Flights.FirstOrDefaultAsync(f => f.Id == bookingRequest.FlightId);
            if (flight == null)
            {
                return NotFound("Flight not found.");
            }

            // count of booked seats
            int bookedSeatsCount = await _bookingRepository.GetBookedSeatsCountAsync(bookingRequest.FlightId);

            // Check if no available seats 
            if (bookedSeatsCount >= flight.SeatsAvailable)
            {
                return BadRequest("Booking full. No available seats.");
            }

            //Create the booking
            var booking = new Booking
            {
                FlightId = bookingRequest.FlightId,
                UserId = bookingRequest.UserId,
                FirstName = bookingRequest.FirstName,
                LastName = bookingRequest.LastName,
                FareAmount = (float)flight.DefaultFareAmount,
                IsCheckedIn = false
            };

            // save the booking
            var createdBooking = await _bookingRepository.CreateBookingAsync(booking);

            // Reduce available seats
            flight.SeatsAvailable -= 1;
            _flightDbContext.Flights.Update(flight);
            await _flightDbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookingById), new { id = createdBooking.BookingId }, createdBooking);
        }

      

   

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }


     
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBookingsByUserId(string userId)
        {
            var bookings = await _bookingRepository.GetBookingsByUserIdAsync(userId);
            if (bookings == null || bookings.Count == 0)
            {
                return NotFound("No bookings found for this user.");
            }

            return Ok(bookings);
        }












































        //[ApiController]
        //[Route("api/[controller]")]
        //public class BookingController : ControllerBase
        //{
        //    private readonly IBookingRepository _bookingRepository;
        //    private readonly FlightDbContext _flightDbContext;

        //    public BookingController(
        //        IBookingRepository bookingRepository,
        //        FlightDbContext flightDbContext)
        //    {
        //        _bookingRepository = bookingRepository;
        //        _flightDbContext = flightDbContext;
        //    }

        //    // Book a flight
        //    [HttpPost("BookFlight")]
        //    public async Task<IActionResult> BookFlight([FromBody] BookingRequest bookingRequest)
        //    {
        //        if (bookingRequest == null)
        //        {
        //            return BadRequest("Booking data is invalid.");
        //        }

        //        var flight = await _flightDbContext.Set<Flight>().FirstOrDefaultAsync(f => f.Id == bookingRequest.FlightId);
        //        if (flight == null)
        //        {
        //            return NotFound("Flight not found.");
        //        }


        //        var booking = new Booking
        //        {
        //            FlightId = bookingRequest.FlightId,
        //            UserId = bookingRequest.UserId,  
        //            FirstName = bookingRequest.FirstName,
        //            LastName = bookingRequest.LastName,

        //            FareAmount = (float)flight.DefaultFareAmount,
        //            IsCheckedIn = false
        //        };


        //        var createdBooking = await _bookingRepository.CreateBookingAsync(booking);

        //        return CreatedAtAction(nameof(GetBookingById), new { id = createdBooking.BookingId }, createdBooking);
        //    }

        //    // Get a booking by ID
        //    [HttpGet("{id}")]
        //    public async Task<IActionResult> GetBookingById(int id)
        //    {
        //        var booking = await _bookingRepository.GetBookingByIdAsync(id);
        //        if (booking == null)
        //        {
        //            return NotFound();
        //        }
        //        return Ok(booking);
        //    }

        //    [HttpGet("user/{userId}")]
        //    public async Task<IActionResult> GetBookingsByUserId(string userId)
        //    {
        //        var bookings = await _bookingRepository.GetBookingsByUserIdAsync(userId);
        //        if (bookings == null || bookings.Count == 0)
        //        {
        //            return NotFound("No bookings found for this user.");
        //        }

        //        return Ok(bookings);
        //    }
    }



}
    


