using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System;
using System.Linq;
using System.Security.Claims;

namespace SmartPayAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionController(AppDbContext context)
        {
            _context = context;
        }

        //[Authorize]
        // [HttpPost("transfer")]
        // public IActionResult Transfer([FromBody] Transaction transaction)
        // {
        //     var senderMobile = User.FindFirst("name")?.Value
        //                        ?? User.FindFirst("Name")?.Value
        //                        ?? User.FindFirst(ClaimTypes.Name)?.Value;

        //     if (senderMobile == null || senderMobile != transaction.SenderMobile)
        //         return Unauthorized("Unauthorized request.");

        //     var sender = _context.Users.FirstOrDefault(u => u.MobileNumber == transaction.SenderMobile);
        //     var receiver = _context.Users.FirstOrDefault(u => u.MobileNumber == transaction.ReceiverMobile);

        //     if (sender == null || receiver == null)
        //         return BadRequest("Sender or receiver not found.");
        //     if (sender.Balance < transaction.Amount)
        //         return BadRequest("Insufficient balance.");

        //     sender.Balance -= transaction.Amount;
        //     receiver.Balance += transaction.Amount;

        //     transaction.Date = DateTime.UtcNow;
        //     _context.Transactions.Add(transaction);
        //     _context.SaveChanges();

        //     return Ok("Transfer successful");
        // }

        [Authorize]
        [HttpGet("history")]
        public IActionResult GetMyTransactions()
        {
            var mobile = User.FindFirst("name")?.Value
                         ?? User.FindFirst("Name")?.Value
                         ?? User.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(mobile))
                return Unauthorized("Invalid token. Cannot read user identity.");

            var transactions = _context.Transactions
                .Where(t => t.SenderMobile == mobile || t.ReceiverMobile == mobile)
                .OrderByDescending(t => t.Date)
                .ToList();

            return Ok(transactions);
        }
    }
}
