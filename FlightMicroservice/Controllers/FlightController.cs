using System.Security.Claims;
using FlightMicroservice.Model;
using FlightMicroservice.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlightMicroservice.Controllers
{
   // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FlightController : ControllerBase
    {

        private readonly IFlightRepository _flightRepository;


        public FlightController(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        //[Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<IActionResult> GetFlights()
        {
            var flights = await _flightRepository.GetFlightsAsync();

            return Ok(flights);
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFlightById(int id)
        {
            var flight = await _flightRepository.GetFlightByIdAsync(id);
            if (flight == null)
            {
                return NotFound();
            }

            return Ok(flight);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddFlight([FromBody] Flight flight)
        {



            if (flight == null)
            {
                return BadRequest();
            }
            //flight.DefaultFareAmount = 100.00f;
            await _flightRepository.AddFlightAsync(flight);

            return CreatedAtAction(nameof(GetFlightById), new { id = flight.Id }, flight);


        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlight(int id, [FromBody] Flight flight)
        {
            if (flight == null || flight.Id != id)
            {
                return BadRequest();
            }

            await _flightRepository.UpdateFlightAsync(flight);
            return Ok();
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            await _flightRepository.DeleteFlightAsync(id);
            return Ok();
        }

        //[Authorize(Roles = "User,Admin")]
        [HttpGet("search")]
        public async Task<IActionResult> SearchFlights([FromQuery] string from, [FromQuery] string to)
        {
            var user = HttpContext.User;

            if (user.Identity.IsAuthenticated)
            {
                var roles = user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
                Console.WriteLine($"User Roles: {string.Join(", ", roles)}"); 
            }
            else
            {
                Console.WriteLine("User is not authenticated.");
            }


            var flights = await _flightRepository.GetFlightsAsync();

           
            var filteredFlights = flights.Where(f => f.From.ToLower() == from.ToLower() && f.To.ToLower() == to.ToLower()).ToList();

            if (filteredFlights.Count == 0)
            {
                return NotFound("No available flights found.");
            }

            return Ok(filteredFlights);



        }
    }
}
