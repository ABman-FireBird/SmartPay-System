using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System.Linq;
using System;

namespace SmartPayAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegisterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Register([FromBody] RegisterRequest model)
        {
            try
            {
                // Validate 11-digit mobile number
                if (string.IsNullOrWhiteSpace(model.MobileNumber) || model.MobileNumber.Length != 11 || !model.MobileNumber.All(char.IsDigit))
                {
                    return BadRequest("Mobile number must be exactly 11 digits.");
                }

                if (_context.Users.Any(u => u.MobileNumber == model.MobileNumber))
                {
                    return BadRequest(new { message = "User with this Mobile Number already exists." });
                }

                var newUser = new User
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    MobileNumber = model.MobileNumber,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Role = "User",
                    Status = "Pending",
                    Balance = 0 // No balance until approved
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                return Ok(new { message = "Registration successful! Wait for admin approval." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Registration failed: {ex.Message}");
            }
        }
    }

    public class RegisterRequest
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
