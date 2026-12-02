using Microsoft.EntityFrameworkCore;
using Triage.Core.Entities;
namespace Triage.Infrastructure.Persistence;

public class TriageDbContext : DbContext
{
    public TriageDbContext(DbContextOptions<TriageDbContext> options)
        : base(options)
    {
    }

    // Add DbSet<T> properties once your entities are in Triage.Core:
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TriageDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}