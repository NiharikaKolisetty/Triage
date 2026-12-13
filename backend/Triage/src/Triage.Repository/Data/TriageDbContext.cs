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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
