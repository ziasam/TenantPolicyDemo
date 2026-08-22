using Microsoft.EntityFrameworkCore;
using System;
using TenantPolicyDemo.Models;
using TenantPolicyDemo.Services;

namespace TenantPolicyDemo.Data
{
    public class TenantPolicyDemoDbContext : DbContext
    {
        private readonly ITenantService _tenantService;

        public TenantPolicyDemoDbContext(
            DbContextOptions<TenantPolicyDemoDbContext> options,
            ITenantService tenantService)
            : base(options)
        {
            _tenantService = tenantService;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Policy> Policies => Set<Policy>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Tenant)
                .WithMany(t => t.Customers)
                .HasForeignKey(c => c.TenantId);

            modelBuilder.Entity<Policy>()
                .HasOne(p => p.Customer)
                .WithMany(c => c.Policies)
                .HasForeignKey(p => p.CustomerId);

            // Tenant isolation
            modelBuilder.Entity<Customer>()
                .HasQueryFilter(c =>
                    c.TenantId == _tenantService.TenantId);

            modelBuilder.Entity<Policy>()
                .HasQueryFilter(p =>
                    p.Customer.TenantId == _tenantService.TenantId);
        }
    }
}