using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System;

namespace SmartPayAPI.Controllers
{
    [ApiController]
    [Route("Auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public class LoginRequest
        {
            public required string MobileNumber { get; set; }
            public required string Password { get; set; }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest model)
        {
            try
            {
                // Validate 11-digit mobile number
                if (string.IsNullOrWhiteSpace(model.MobileNumber) || model.MobileNumber.Length != 11 || !model.MobileNumber.All(char.IsDigit))
                {
                    return BadRequest("Mobile number must be exactly 11 digits.");
                }

                var user = _context.Users.FirstOrDefault(u => u.MobileNumber == model.MobileNumber && u.Status == "Approved");

                if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                {
                    return Unauthorized("Invalid credentials or account not approved.");
                }

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, user.MobileNumber),
                    new Claim(ClaimTypes.NameIdentifier, user.MobileNumber),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: null,
                    claims: claims,
                    expires: DateTime.Now.AddHours(5),
                    signingCredentials: creds
                );

                var jwt = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new
                {
                    token = jwt,
                    user = new
                    {
                        user.FullName,
                        user.Email,
                        user.MobileNumber,
                        user.Role,
                        user.Balance
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Login failed: {ex.Message}");
            }
        }
    }
}
