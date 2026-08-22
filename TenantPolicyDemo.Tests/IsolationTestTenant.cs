using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TenantPolicyDemo.Data;
using TenantPolicyDemo.Models;
using TenantPolicyDemo.Services;

namespace TenantPolicyDemo.Tests;

public class IsolationTestTenant
{
    private static (TenantPolicyDemoDbContext Context, SqliteConnection Connection)
        CreateDbContext(int tenantId)
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var tenantService = new TestTenantService(tenantId);

        var options = new DbContextOptionsBuilder<TenantPolicyDemoDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new TenantPolicyDemoDbContext(
            options,
            tenantService);

        context.Database.EnsureCreated();

        return (context, connection);
    }

    private class TestTenantService : ITenantService
    {
        public int TenantId { get; }

        public TestTenantService(int tenantId)
        {
            TenantId = tenantId;
        }
    }

    [Fact]
    public async Task AccessOwnCustomerPolicy()
    {
        var (db, connection) = CreateDbContext(1);

        try
        {
            var tenant = new Tenant
            {
                Name = "Tenant 1"
            };

            db.Tenants.Add(tenant);
            await db.SaveChangesAsync();

            var customer = new Customer
            {
                TenantId = tenant.Id,
                Name = "John Doe"
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync();

            var policy = new Policy
            {
                CustomerId = customer.Id,
                PolicyNumber = "PL101",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(10)),
                PremiumAmount = 1500
            };

            db.Policies.Add(policy);
            await db.SaveChangesAsync();

            var result = await db.Policies
                .FirstOrDefaultAsync(p =>
                    p.CustomerId == customer.Id);

            Assert.NotNull(result);
            Assert.Equal("PL101", result.PolicyNumber);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task CannotAccessOwnCustomerPolicy()
    {
        var (db, connection) = CreateDbContext(1);

        try
        {
            var tenant1 = new Tenant
            {
                Name = "Tenant 1"
            };

            var tenant2 = new Tenant
            {
                Name = "Tenant 2"
            };

            db.Tenants.AddRange(tenant1, tenant2);
            await db.SaveChangesAsync();

            var customer2 = new Customer
            {
                TenantId = tenant2.Id,
                Name = "Tenant 2 Customer"
            };

            db.Customers.Add(customer2);
            await db.SaveChangesAsync();

            var policy2 = new Policy
            {
                CustomerId = customer2.Id,
                PolicyNumber = "PL201",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(10)),
                PremiumAmount = 3000
            };

            db.Policies.Add(policy2);
            await db.SaveChangesAsync();

            var result = await db.Policies
                .FirstOrDefaultAsync(p =>
                    p.CustomerId == customer2.Id);

            Assert.Null(result);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task ExpiringPoliciesOnlyReturnCurrentTenantsPolicies()
    {
        var (db, connection) = CreateDbContext(1);

        try
        {
            var tenant1 = new Tenant
            {
                Name = "Tenant 1"
            };

            var tenant2 = new Tenant
            {
                Name = "Tenant 2"
            };

            db.Tenants.AddRange(tenant1, tenant2);
            await db.SaveChangesAsync();

            var customer1 = new Customer
            {
                TenantId = tenant1.Id,
                Name = "Tenant 1 Customer"
            };

            var customer2 = new Customer
            {
                TenantId = tenant2.Id,
                Name = "Tenant 2 Customer"
            };

            db.Customers.AddRange(customer1, customer2);
            await db.SaveChangesAsync();

            var tenant1Policy = new Policy
            {
                CustomerId = customer1.Id,
                PolicyNumber = "POL-1001",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(10)),
                PremiumAmount = 1000
            };

            var tenant2Policy = new Policy
            {
                CustomerId = customer2.Id,
                PolicyNumber = "POL-2001",
                ExpirationDate = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(5)),
                PremiumAmount = 2000
            };

            db.Policies.AddRange(
                tenant1Policy,
                tenant2Policy);

            await db.SaveChangesAsync();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var endDate = today.AddDays(30);

            var results = await db.Policies
                .Where(p =>
                    p.ExpirationDate >= today &&
                    p.ExpirationDate <= endDate)
                .ToListAsync();

            Assert.Single(results);

            Assert.Equal(
                "POL-1001",
                results[0].PolicyNumber);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}