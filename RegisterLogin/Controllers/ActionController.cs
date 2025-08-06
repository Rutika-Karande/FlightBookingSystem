using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RegisterLogin.Data;
using RegisterLogin.Model;

namespace RegisterLogin.Controllers
{
    //https://localhost:7253/api/User/Register
    [Route("api/[controller]")]
    [ApiController]
    public class ActionController : ControllerBase
    {
        private readonly string? _adminEmail;
        private readonly string? _adminPassword;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly string? _jwtKey;
        private readonly string? _jwtIssuer;
        private readonly string? _jwtAudience;
        private readonly int _JwtExpiry;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ActionController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtKey = configuration["Jwt:Key"];
            _jwtIssuer = configuration["Jwt:Issuer"];
            _jwtAudience = configuration["Jwt:Audience"];
            _JwtExpiry = int.Parse(configuration["Jwt:ExpiryMinutes"]);
            _adminEmail = configuration["Admin:Email"];
            _adminPassword = configuration["Admin:Password"];
            _roleManager = roleManager;


        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] Register model)
        {
            if (model == null || string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
            {
                return BadRequest(new { success = false, message = "Invalid Registration Details" });
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return Conflict(new { success = false, message = "Email already exists!" });
            }



            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Name = model.Username,
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { success = false, message = "Registration failed!", errors = result.Errors });

            }


            //admin assign role
            if (model.Email == _adminEmail)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "User");
            }


            return Ok(new { success = true, message = "User registered successfully!" });
        }



        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] Login model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Invalid username or password" });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
            {
                return Unauthorized(new { success = false, message = "Invalid username or password" });
            }


            var roles = await _userManager.GetRolesAsync(user);
            var isAdmin = roles.Contains("Admin");

            var token = GenerateJwtToken(user);

            // Log or return the roles
            Console.WriteLine($"User Roles: {string.Join(", ", roles)}");

            var responseMessage = isAdmin ? "Admin login successful" : "User login successful";

         

            return Ok(new
            {
                success = true,
                message = responseMessage,
                token,
                userId=user.Id,
                roles=roles
            });


        }
        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var authClaims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub,user.Id),
                    new Claim(JwtRegisteredClaimNames.Email,user.Email),

                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                    new Claim("Name",user.Name),
                    new Claim(JwtRegisteredClaimNames.Iss,_jwtIssuer)
                };

            //admin
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }


            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
            (
                claims: authClaims,
                expires: DateTime.Now.AddMinutes(_JwtExpiry),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            _signInManager.SignOutAsync();
            return Ok("User Logged out Successfully");
        }



    }
}
