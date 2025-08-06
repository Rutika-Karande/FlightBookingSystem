using CheckInMicroservice.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CheckInMicroservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckInController : ControllerBase
    {

        private readonly ICheckInRepository _checkinRepository;

        public CheckInController(ICheckInRepository checkinRepository)
        {
            _checkinRepository = checkinRepository;
        }

      
        [HttpPost("{bookingId}")]
        public async Task<IActionResult> CheckinPassenger(int bookingId)
        {
            try
            {
                var checkin = await _checkinRepository.CheckinPassengerAsync(bookingId);
                return Ok(checkin);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

      
        [HttpGet("{bookingId}")]
        public async Task<IActionResult> GetCheckinByBookingId(int bookingId)
        {
            var checkin = await _checkinRepository.GetCheckinByBookingIdAsync(bookingId);
            if (checkin == null)
            {
                return NotFound("Check-in not found.");
            }
            return Ok(checkin);
        }


    }
}
