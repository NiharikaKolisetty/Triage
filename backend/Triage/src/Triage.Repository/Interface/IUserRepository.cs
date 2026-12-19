using Triage.Domain.Models;

namespace Triage.Repository.Interface
{
    /// <summary>
    /// Data access for <see cref="User"/> entities.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Gets a user by email. The entity is tracked so callers can modify it and call <see cref="UpdateAsync"/>.
        /// </summary>
        /// <param name="email">The normalized email address.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The user, or <c>null</c> when not found.</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a user.
        /// </summary>
        /// <param name="user">The user to add.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The saved user.</returns>
        Task<User> AddAsync(User user, CancellationToken cancellationToken);

        /// <summary>
        /// Saves changes to a user.
        /// </summary>
        /// <param name="user">The user to update.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        Task UpdateAsync(User user, CancellationToken cancellationToken);
    }
}
