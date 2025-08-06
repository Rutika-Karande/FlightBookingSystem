using FlightMicroservice.Data;
using FlightMicroservice.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightMicroservice.Repository
{
    public class FlightRepository : IFlightRepository
    {
        private readonly FlightDbContext _context;
        public FlightRepository(FlightDbContext context)
        {
            _context = context;

        }
  
        public async Task<IEnumerable<Flight>> GetFlightsAsync()
        {
            return await _context.Flights.ToListAsync();
        }

     
        public async Task<Flight> GetFlightByIdAsync(int id)
        {
            return await _context.Flights.FirstOrDefaultAsync(f => f.Id == id);

        }

      
        public async Task AddFlightAsync(Flight flight)
        {
            await _context.Flights.AddAsync(flight);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateFlightAsync(Flight flight)
        {
            _context.Flights.Update(flight);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteFlightAsync(int id)
        {

            var flight = await GetFlightByIdAsync(id);
            if (flight != null)
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
            }
        }
        
       

    }
    }
