using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;
using Triage.Repository.Data;
using Triage.Repository.Interface;

namespace Triage.Repository.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TriageDbContext _context;

    public UserRepository(TriageDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}