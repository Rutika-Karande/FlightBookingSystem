using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RegisterLogin.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
   
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult UserAction()
        {
            return Ok(":User");
        }

    }
}
