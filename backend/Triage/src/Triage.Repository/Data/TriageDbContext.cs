using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;

namespace Triage.Repository.Data
{
    public class TriageDbContext : DbContext
    {
        public TriageDbContext(DbContextOptions<TriageDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Departments");

                entity.HasKey(d => d.Id);

                entity.Property(d => d.DepartmentCode)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(d => d.DepartmentName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(d => d.DateCreated)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(d => d.DepartmentCode)
                    .IsUnique();
            });
        }
    }
}