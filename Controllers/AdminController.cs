using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System.Linq;

namespace SmartPayAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("pending-users")]
        public IActionResult GetPendingUsers()
        {
            try
            {
                var users = _context.Users
                    .Where(u => u.Status == "Pending")
                    .Select(u => new
                    {
                        u.FullName,
                        u.Email,
                        u.MobileNumber,
                        u.Role,
                        u.Status
                    })
                    .ToList();

                return Ok(users);
            }
            catch
            {
                return StatusCode(500, "Error fetching pending users.");
            }
        }

        [HttpPost("approve-user")]
        public IActionResult ApproveUser([FromBody] string mobileNumber)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.MobileNumber == mobileNumber);
                if (user == null) return NotFound("User not found.");

                if (user.Status == "Approved")
                    return BadRequest("User is already approved.");

                // Create SYSTEM user if not exists
                var systemUser = _context.Users.FirstOrDefault(u => u.MobileNumber == "SYSTEM");
                if (systemUser == null)
                {
                    systemUser = new User
                    {
                        FullName = "System User",
                        Email = "system@smartpay.com",
                        MobileNumber = "SYSTEM",
                        PasswordHash = "",
                        Role = "System",
                        Status = "Approved",
                        Balance = 0
                    };
                    _context.Users.Add(systemUser);
                    _context.SaveChanges();
                }

                // Approve user and credit ₹5000
                user.Status = "Approved";
                user.Balance += 5000;

                _context.Transactions.Add(new Transaction
                {
                    SenderMobile = "SYSTEM",
                    ReceiverMobile = user.MobileNumber,
                    Amount = 5000,
                    Type = "Initial Deposit",
                    Date = DateTime.UtcNow
                });

                // OPTIONAL: Backfill old approved users (only once)
                var usersToBackfill = _context.Users
                    .Where(u => u.Status == "Approved" && u.Balance == 0 && u.MobileNumber != user.MobileNumber)
                    .ToList();

                foreach (var u in usersToBackfill)
                {
                    u.Balance += 5000;

                    _context.Transactions.Add(new Transaction
                    {
                        SenderMobile = "SYSTEM",
                        ReceiverMobile = u.MobileNumber,
                        Amount = 5000,
                        Type = "Backfilled Initial Deposit",
                        Date = DateTime.UtcNow
                    });
                }

                _context.SaveChanges();
                return Ok("User approved and ₹5000 credited. Older approved users also backfilled.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error approving user: {ex.Message}");
            }
        }
    }
}
