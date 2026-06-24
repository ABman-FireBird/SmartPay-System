using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartPayAPI.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BeneficiaryController : ControllerBase
{
    private readonly AppDbContext _context;

    public BeneficiaryController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet]
    public IActionResult Get()
    {
        var mobile = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(mobile)) return Unauthorized();

        var data = _context.Beneficiaries
            .Where(b => b.OwnerMobile == mobile)
            .Select(b => new { b.Id, b.FullName, b.BeneficiaryMobile })
            .ToList();

        return Ok(data);
    }

    [Authorize]
    [HttpPost]
    public IActionResult Post([FromBody] Beneficiary model)
    {
        var ownerMobile = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(ownerMobile)) return Unauthorized();

        if (model.BeneficiaryMobile == ownerMobile)
            return BadRequest("You cannot add yourself as a beneficiary.");

        if (model.BeneficiaryMobile == "03339151214")
            return BadRequest("Cannot add admin as a beneficiary.");

        try
        {
            string beneficiaryMobile = model.BeneficiaryMobile.Trim();
            string fullName = model.FullName.Trim();

            var beneficiaryUser = _context.Users.FirstOrDefault(u => u.MobileNumber == beneficiaryMobile);
            if (beneficiaryUser == null)
                return BadRequest("Beneficiary mobile is not registered.");

            if (beneficiaryUser.Status != "Approved")
                return BadRequest("Cannot add a user who is not yet approved.");

            bool alreadyExists = _context.Beneficiaries.Any(b =>
                b.OwnerMobile == ownerMobile && b.BeneficiaryMobile == beneficiaryMobile);
            if (alreadyExists)
                return BadRequest("This beneficiary is already added.");

            var beneficiary = new Beneficiary
            {
                OwnerMobile = ownerMobile,
                FullName = fullName,
                BeneficiaryMobile = beneficiaryMobile
            };

            _context.Beneficiaries.Add(beneficiary);
            _context.SaveChanges();

            return Ok(new { message = "Beneficiary added successfully." });
        }
        catch (DbUpdateException dbEx)
        {
            string fullError = dbEx.Message;
            var inner = dbEx.InnerException;
            while (inner != null)
            {
                fullError += " --> " + inner.Message;
                inner = inner.InnerException;
            }

            return StatusCode(500, "Database error: " + fullError);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Internal error: " + ex.Message);
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var mobile = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(mobile)) return Unauthorized();

        var beneficiary = _context.Beneficiaries.FirstOrDefault(b => b.Id == id && b.OwnerMobile == mobile);
        if (beneficiary == null) return NotFound("Beneficiary not found or doesn't belong to you.");

        try
        {
            _context.Beneficiaries.Remove(beneficiary);
            _context.SaveChanges();
            return Ok(new { message = "Beneficiary deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Delete failed: {ex.Message}");
        }
    }
}
