using Triage.Domain.Models;

namespace Triage.Repository.Interface
{
    /// <summary>
    /// Data access for <see cref="Category"/> entities.
    /// </summary>
    public interface ICategoryRepository
    {
        /// <summary>
        /// Gets all categories ordered by name (read-only).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The categories.</returns>
        Task<List<Category>> GetAllAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Gets a category by identifier. The entity is tracked so it can be updated or deleted.
        /// </summary>
        /// <param name="id">The category identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The category, or <c>null</c> when not found.</returns>
        Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Checks whether a category code is already used.
        /// </summary>
        /// <param name="categoryCode">The normalized code.</param>
        /// <param name="excludeId">A category identifier to ignore (used when updating), or <c>null</c>.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when the code is used by another category.</returns>
        Task<bool> ExistsByCodeAsync(string categoryCode, int? excludeId, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a category.
        /// </summary>
        /// <param name="category">The category to add.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The saved category.</returns>
        Task<Category> AddAsync(Category category, CancellationToken cancellationToken);

        /// <summary>
        /// Saves changes to a category.
        /// </summary>
        /// <param name="category">The category to update.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The saved category.</returns>
        Task<Category> UpdateAsync(Category category, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a category.
        /// </summary>
        /// <param name="category">The category to delete.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when a row was deleted.</returns>
        Task<bool> DeleteAsync(Category category, CancellationToken cancellationToken);
    }
}
