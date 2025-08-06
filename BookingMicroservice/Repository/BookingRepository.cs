using BookingMicroservice.Data;
using BookingMicroservice.Model;
using FlightMicroservice.Data;
using Microsoft.EntityFrameworkCore;
using RegisterLogin.Data;

namespace BookingMicroservice.Repository
{
    public class BookingRepository : IBookingRepository
    {


        private readonly BookingDbContext _context;
        private readonly FlightDbContext _flightDbContext;
        private readonly ApplicationDbContext _userDbContext; 

        public BookingRepository(BookingDbContext context, FlightDbContext flightDbContext, ApplicationDbContext userDbContext)
        {
            _context = context;
            _flightDbContext = flightDbContext;
            _userDbContext = userDbContext;
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            try
            {
                // Check if flight exists
                var flightExists = await _flightDbContext.Flights.FirstOrDefaultAsync(f => f.Id == booking.FlightId);
                if (flightExists==null)
                {
                    throw new KeyNotFoundException("Flight not found.");
                }

                // Get the count of booked seats
                int bookedSeatsCount = await GetBookedSeatsCountAsync(booking.FlightId);


                // Check available seats
                if (bookedSeatsCount >= flightExists.SeatsAvailable)
                {
                    throw new Exception("Booking full. No available seats.");
                }


                // Check if user exists in the database
                var userExists = await _userDbContext.Users.AnyAsync(u => u.Id == booking.UserId);
                if (!userExists)
                {
                    throw new KeyNotFoundException("User not found.");
                }

                // Generate Seat Number
                booking.SeatNumber = await GenerateSeatNumberAsync(booking.FlightId);

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                return booking;
            }
            catch (KeyNotFoundException ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<int> GetBookedSeatsCountAsync(int flightId)
        {
            return await _context.Bookings.CountAsync(b => b.FlightId == flightId);
        }


        public async Task<string> GenerateSeatNumberAsync(int flightId)
        {
            try
            {
                var flight = await _flightDbContext.Flights.FirstOrDefaultAsync(f => f.Id == flightId);
                if (flight == null || flight.SeatsAvailable <= 0)
                    throw new Exception("No available seats.");

                var bookedSeats = await _context.Bookings
                    .Where(b => b.FlightId == flightId)
                    .Select(b => b.SeatNumber)
                    .ToListAsync();

                for (int row = 1; row <= flight.TotalSeats / 10; row++)
                {
                    for (char col = 'A'; col <= 'J'; col++)
                    {
                        string seat = $"{row}{col}";
                        if (!bookedSeats.Contains(seat))
                        {
                            return seat;
                        }
                    }
                }

                throw new Exception("No available seats.");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


        }

        //  Retrieve booking by ID
        public async Task<Booking> GetBookingByIdAsync(int bookingId)
        {
            return await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        //  Retrieve all bookings for a specific user
        public async Task<List<Booking>> GetBookingsByUserIdAsync(string userId)
        {
            return await _context.Bookings.Where(b => b.UserId == userId).ToListAsync();
        }

        //  Cancel a booking
        public async Task<bool> CancelBookingAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
            {
                return false;
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }
    









    //private readonly BookingDbContext _context;
    //private readonly FlightDbContext _flightDbContext;

    //public BookingRepository(BookingDbContext context, FlightDbContext flightDbContext)
    //{
    //    _context = context;
    //    _flightDbContext = flightDbContext;
    //}


    //public async Task<Booking> CreateBookingAsync(Booking booking)
    //{
    //    try
    //    {
    //        var flightExists = await _flightDbContext.Flights.AnyAsync(f => f.Id == booking.FlightId);
    //        if (!flightExists)
    //        {
    //            throw new KeyNotFoundException("Flight not found.");
    //        }
    //        booking.SeatNumber = await GenerateSeatNumberAsync(booking.FlightId);

    //        _context.Bookings.Add(booking);
    //        await _context.SaveChangesAsync();
    //        return booking;
    //    }
    //    catch(KeyNotFoundException ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }


    //}



    //public async Task<string> GenerateSeatNumberAsync(int flightId)
    //{
    //    try
    //    {
    //        var flight = await _flightDbContext.Flights.FirstOrDefaultAsync(f => f.Id == flightId);
    //        if (flight == null || flight.SeatsAvailable <= 0)
    //            throw new Exception("No available seats.");

    //        var bookedSeats = await _context.Bookings
    //            .Where(b => b.FlightId == flightId)
    //            .Select(b => b.SeatNumber)
    //            .ToListAsync();

    //        for (int row = 1; row <= flight.TotalSeats / 10; row++)
    //        {
    //            for (char col = 'A'; col <= 'J'; col++)
    //            {
    //                string seat = $"{row}{col}";
    //                if (!bookedSeats.Contains(seat))
    //                {
    //                    return seat;
    //                }
    //            }
    //        }

    //        throw new Exception("No available seats.");
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }


    //}



    //public async Task<Booking> GetBookingByIdAsync(int bookingId)
    //{
    //    return await _context.Bookings
    //        .FirstOrDefaultAsync(b => b.BookingId == bookingId);
    //}



    //public async Task<List<Booking>> GetBookingsByUserIdAsync(string userId)
    //{
    //    return await _context.Bookings
    //        .Where(b => b.UserId == userId)
    //        .ToListAsync();
    //}


    //public async Task<bool> CancelBookingAsync(int bookingId)
    //{
    //    var booking = await _context.Bookings.FindAsync(bookingId);
    //    if (booking == null)
    //    {
    //        return false;
    //    }

    //    _context.Bookings.Remove(booking);
    //    await _context.SaveChangesAsync();
    //    return true;
    //}

}
}
