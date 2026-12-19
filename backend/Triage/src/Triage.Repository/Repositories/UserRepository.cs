using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;
using Triage.Repository.Data;
using Triage.Repository.Interface;

namespace Triage.Repository.Repositories
{
    /// <summary>
    /// Entity Framework Core implementation of <see cref="IUserRepository"/>.
    /// Handles all database access for <see cref="User"/> entities.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly TriageDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> class.
        /// </summary>
        /// <param name="context">The database context used to access user data.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        public UserRepository(TriageDbContext context)
        {
            this._context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets a user by email address.
        /// The entity is tracked on purpose so that changes made to it, such as a new password hash
        /// or a password reset token, can be saved by <see cref="UpdateAsync"/>.
        /// </summary>
        /// <param name="email">The normalized (trimmed, lower-case) email address to look for.</param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns>The matching user, or <c>null</c> when no user has that email address.</returns>
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await this._context.Users
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        /// <summary>
        /// Adds a new user to the database and saves the change.
        /// </summary>
        /// <param name="user">The user to add. The password must already be hashed.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The saved user, including its database-generated identifier.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the insert, for example when the email unique index is violated.
        /// </exception>
        public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
        {
            await this._context.Users.AddAsync(user, cancellationToken);
            await this._context.SaveChangesAsync(cancellationToken);
            return user;
        }

        /// <summary>
        /// Saves the changes made to an existing user.
        /// </summary>
        /// <param name="user">The user that contains the updated values.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when the changes have been saved.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the update, for example when a unique index is violated.
        /// </exception>
        public async Task UpdateAsync(User user, CancellationToken cancellationToken)
        {
            this._context.Users.Update(user);
            await this._context.SaveChangesAsync(cancellationToken);
        }
    }
}