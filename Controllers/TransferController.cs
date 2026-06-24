using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class TransferController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransferController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Transfer/beneficiaries
    [Authorize]
    [HttpGet("beneficiaries")]
    public IActionResult GetMyBeneficiaries()
    {
        try
        {
            var mobile = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(mobile))
                return Unauthorized("Token missing or invalid.");

            var list = _context.Beneficiaries
                .Where(b => b.OwnerMobile == mobile)
                .Select(b => new
                {
                    fullName = b.FullName,
                    beneficiaryMobile = b.BeneficiaryMobile
                })
                .ToList();

            return Ok(list);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to fetch beneficiaries: {ex.Message}");
        }
    }

    // POST: api/Transfer
    [Authorize]
    [HttpPost]
    public IActionResult Transfer([FromBody] TransferRequest request)
    {
        try
        {
            var senderMobile = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(senderMobile))
                return Unauthorized("Invalid token.");

            if (request.ReceiverMobile == senderMobile)
                return BadRequest("You cannot send money to yourself.");

            if (request.ReceiverMobile == "03339151214")
                return BadRequest("Cannot transfer money to the admin.");

            if (request.Amount <= 0)
                return BadRequest("Amount must be greater than 0.");

            var sender = _context.Users.FirstOrDefault(u => u.MobileNumber == senderMobile);
            if (sender == null)
                return NotFound("Sender not found.");

            if (sender.Status != "Approved")
                return BadRequest("Your account is not approved yet. You cannot make transfers.");

            var receiver = _context.Users.FirstOrDefault(u => u.MobileNumber == request.ReceiverMobile);
            if (receiver == null)
                return BadRequest("Receiver does not exist.");

            if (receiver.Status != "Approved")
                return BadRequest("Receiver is not approved yet. You cannot transfer to them.");

            if (sender.Balance < request.Amount)
                return BadRequest("Insufficient balance.");

            // Perform balance update
            sender.Balance -= request.Amount;
            receiver.Balance += request.Amount;

            // Save transaction
            var transaction = new Transaction
            {
                SenderMobile = senderMobile,
                ReceiverMobile = receiver.MobileNumber,
                Amount = request.Amount,
                Type = request.Type,
                Date = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return Ok(new
            {   
                message = "Transfer successful.",
                amount = request.Amount,
                type = request.Type,
                date = DateTime.Now.ToString("yyyy-MM-dd"),
                time = DateTime.Now.ToString("HH:mm:ss"),
                senderName = sender.FullName,
                senderMobile = sender.MobileNumber,
                receiverName = receiver.FullName,
                receiverMobile = receiver.MobileNumber
            });



        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Unexpected error: {ex.Message}");
        }
    }
}

public class TransferRequest
{
    public string ReceiverMobile { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
}
