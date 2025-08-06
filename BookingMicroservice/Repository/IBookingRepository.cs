using BookingMicroservice.Model;

namespace BookingMicroservice.Repository
{
    public interface IBookingRepository
    {
       

        Task<Booking> CreateBookingAsync(Booking booking);


        Task<Booking> GetBookingByIdAsync(int bookingId);


        Task<List<Booking>> GetBookingsByUserIdAsync(string userId);


        Task<bool> CancelBookingAsync(int bookingId);


        Task<int> GetBookedSeatsCountAsync(int flightId);


    }
}
