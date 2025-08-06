using CheckInMicroservice.Data;
using CheckInMicroservice.Migrations;
using CheckInMicroservice.Model;
using Microsoft.EntityFrameworkCore;
using CheckIn = CheckInMicroservice.Model.CheckIn;

namespace CheckInMicroservice.Repository
{
    public class CheckInRepository:ICheckInRepository
    {

        private readonly CheckInDbContext _context;
        private readonly HttpClient _httpClient;

        public CheckInRepository(CheckInDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<CheckIn> CheckinPassengerAsync(int bookingId)
        {
            // Fetch Booking Details
            var booking = await _httpClient.GetFromJsonAsync<BookingDetails>(
                $"http://localhost:5080/api/Booking/{bookingId}"
            );

            if (booking == null)
            {
                throw new Exception("Booking not found.");
            }

            if (await _context.Checkins.AnyAsync(c => c.BookingId == bookingId))
            {
                throw new Exception("Passenger already checked in.");
            }

            var checkin = new CheckIn
            {
                BookingId = bookingId,
                SeatNumber = booking.SeatNumber,
                IsCheckedIn = true
                
            };

            _context.Checkins.Add(checkin);
            await _context.SaveChangesAsync();

            //Update CheckInStatus in Booking Table using Raw SQL**
            await _context.Database.ExecuteSqlRawAsync($"UPDATE Bookings SET IsCheckedIn = 1 WHERE BookingId = {bookingId}");

            return checkin;
        }


        public async Task<CheckIn> GetCheckinByBookingIdAsync(int bookingId)
        {
            return await _context.Checkins.FirstOrDefaultAsync(c => c.BookingId == bookingId);
        }

    }
   
}
