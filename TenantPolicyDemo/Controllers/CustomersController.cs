using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using TenantPolicyDemo.Data;

namespace TenantPolicyDemo.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly TenantPolicyDemoDbContext _db;

        public CustomersController(TenantPolicyDemoDbContext db)
        {
            _db = db;
        }

        [HttpGet("{customerId:int}/policy")]
        public async Task<IActionResult> GetPolicy(int customerId)
        {
            var policy = await _db.Policies
                .Include(p => p.Customer)
                .FirstOrDefaultAsync(p =>
                    p.CustomerId == customerId);

            if (policy == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                policy.Id,
                policy.PolicyNumber,
                policy.ExpirationDate,
                policy.PremiumAmount
            });
        }
    }
}
