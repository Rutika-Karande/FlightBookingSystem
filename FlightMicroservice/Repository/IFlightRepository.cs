using FlightMicroservice.Model;

namespace FlightMicroservice.Repository
{
    public interface IFlightRepository
    {
        Task<Flight> GetFlightByIdAsync(int id);
        Task<IEnumerable<Flight>> GetFlightsAsync();
        Task AddFlightAsync(Flight flight);
        Task UpdateFlightAsync(Flight flight);
        Task DeleteFlightAsync(int id);
    }
}
