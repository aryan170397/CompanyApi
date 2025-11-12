using CompanyApi.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CompanyApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts)
            : base(opts) { }

        public DbSet<Department> Departments { get; set; } = default!;
        public DbSet<Employee> Employees { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Department
            builder.Entity<Department>(b =>
            {
                b.HasKey(d => d.Id);
                b.Property(d => d.Name).IsRequired().HasMaxLength(200);
                b.Property(d => d.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                b.Property(d => d.LastUpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Employee
            builder.Entity<Employee>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Name).IsRequired().HasMaxLength(200);
                b.Property(e => e.Salary).HasColumnType("decimal(18,2)");
                b.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                b.Property(e => e.LastUpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                b.HasOne(e => e.Department)
                 .WithMany(d => d.Employees)
                 .HasForeignKey(e => e.DepartmentId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Department>().HasQueryFilter(d => !d.IsDeleted);
        }
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            var utcNow = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;
                if (entry.State == EntityState.Added)
                {
                    if (entity.CreatedAt == default) entity.CreatedAt = utcNow;
                    entity.LastUpdatedAt = utcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entity.LastUpdatedAt = utcNow;
                }
            }
        }
    }
}
