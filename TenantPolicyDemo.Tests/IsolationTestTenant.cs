using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TenantPolicyDemo.Data;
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
}