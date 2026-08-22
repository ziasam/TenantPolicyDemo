using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using TenantPolicyDemo.Data;

namespace TenantPolicyDemo.Controllers
{
    [ApiController]
    [Route("api/policies")]
    public class PoliciesController : ControllerBase
    {
        private readonly TenantPolicyDemoDbContext _db;

        public PoliciesController(TenantPolicyDemoDbContext db)
        {
            _db = db;
        }

        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring(
            [FromQuery] int withinDays = 30)
        {
            if (withinDays < 0)
            {
                return BadRequest(
                    "withinDays must be greater than or equal to zero.");
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var endDate = today.AddDays(withinDays);

            var policies = await _db.Policies
                .Where(p =>
                    p.ExpirationDate >= today &&
                    p.ExpirationDate <= endDate)
                .Select(p => new
                {
                    p.Id,
                    p.PolicyNumber,
                    p.ExpirationDate,
                    p.PremiumAmount,
                    CustomerName = p.Customer.Name
                })
                .ToListAsync();

            return Ok(policies);
        }
    }
}
