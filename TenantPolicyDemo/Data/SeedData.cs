using System;
using TenantPolicyDemo.Models;

namespace TenantPolicyDemo.Data
{
    public static class DbSeeder
    {
        public static void Seed(TenantPolicyDemoDbContext db)
        {
            if (db.Tenants.Any())
                return;

            var tenant1 = new Tenant
            {
                Name = "Toyota"
            };

            var tenant2 = new Tenant
            {
                Name = "BMW"
            };

            db.Tenants.AddRange(tenant1, tenant2);
            db.SaveChanges();

            var customer1 = new Customer
            {
                TenantId = tenant1.Id,
                Name = "John Dow"
            };

            var customer2 = new Customer
            {
                TenantId = tenant1.Id,
                Name = "Jessica Jones"
            };

            var customer3 = new Customer
            {
                TenantId = tenant2.Id,
                Name = "Mitchel Stark"
            };

            db.Customers.AddRange(
                customer1,
                customer2,
                customer3);

            db.SaveChanges();

            var policies = new List<Policy>
        {
            new()
            {
                CustomerId = customer1.Id,
                PolicyNumber = "PL101",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(10)),
                PremiumAmount = 1500
            },

            new()
            {
                CustomerId = customer2.Id,
                PolicyNumber = "PL102",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(60)),
                PremiumAmount = 2000
            },

            new()
            {
                CustomerId = customer3.Id,
                PolicyNumber = "PL201",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(5)),
                PremiumAmount = 3000
            }
        };

            db.Policies.AddRange(policies);
            db.SaveChanges();
        }
    }
}
