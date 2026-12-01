using Microsoft.EntityFrameworkCore;

namespace Triage.Infrastructure.Persistence;

public class TriageDbContext : DbContext
{
    public TriageDbContext(DbContextOptions<TriageDbContext> options)
        : base(options)
    {
    }

    // Add DbSet<T> properties once your entities are in Triage.Core:
    // public DbSet<Ticket> Tickets => Set<Ticket>();
}