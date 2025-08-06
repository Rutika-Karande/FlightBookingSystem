using CheckInMicroservice.Model;

namespace CheckInMicroservice.Repository
{
    public interface ICheckInRepository
    {

        Task<CheckIn> CheckinPassengerAsync(int bookingId);
        Task<CheckIn> GetCheckinByBookingIdAsync(int bookingId);
    }
}
