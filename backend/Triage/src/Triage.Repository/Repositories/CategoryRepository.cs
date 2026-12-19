using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;
using Triage.Repository.Data;
using Triage.Repository.Interface;

namespace Triage.Repository.Repositories
{
    /// <summary>
    /// Entity Framework Core implementation of <see cref="ICategoryRepository"/>.
    /// Handles all database access for <see cref="Category"/> entities.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly TriageDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryRepository"/> class.
        /// </summary>
        /// <param name="context">The database context used to access category data.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        public CategoryRepository(TriageDbContext context)
        {
            this._context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets all categories ordered by category name.
        /// The query is read-only, so the returned entities are not tracked.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns>A list of all categories, ordered by name. The list is empty when none exist.</returns>
        public async Task<List<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await this._context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Gets a single category by its identifier.
        /// The entity is tracked on purpose so that changes made to it can be saved
        /// by <see cref="UpdateAsync"/> or removed by <see cref="DeleteAsync"/>.
        /// </summary>
        /// <param name="id">The identifier of the category to find.</param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns>The matching category, or <c>null</c> when no category has that identifier.</returns>
        public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await this._context.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        /// <summary>
        /// Checks whether a category code is already used by another category.
        /// The query is read-only, so no entities are tracked.
        /// </summary>
        /// <param name="categoryCode">The normalized (trimmed, upper-case) category code to look for.</param>
        /// <param name="excludeId">
        /// The identifier of a category to ignore, used when updating so a category does not
        /// conflict with itself. Pass <c>null</c> when creating a new category.
        /// </param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns><c>true</c> when another category already uses the code; otherwise <c>false</c>.</returns>
        public async Task<bool> ExistsByCodeAsync(string categoryCode, int? excludeId, CancellationToken cancellationToken)
        {
            return await this._context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.CategoryCode == categoryCode
                            && (excludeId == null || c.Id != excludeId), cancellationToken);
        }

        /// <summary>
        /// Adds a new category to the database and saves the change.
        /// </summary>
        /// <param name="category">The category to add.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The saved category, including its database-generated identifier.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the insert, for example when a unique index is violated.
        /// </exception>
        public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken)
        {
            await this._context.Categories.AddAsync(category, cancellationToken);
            await this._context.SaveChangesAsync(cancellationToken);
            return category;
        }

        /// <summary>
        /// Saves the changes made to an existing category.
        /// </summary>
        /// <param name="category">The category that contains the updated values.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The saved category.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the update, for example when a unique index is violated.
        /// </exception>
        public async Task<Category> UpdateAsync(Category category, CancellationToken cancellationToken)
        {
            this._context.Categories.Update(category);
            await this._context.SaveChangesAsync(cancellationToken);
            return category;
        }

        /// <summary>
        /// Removes a category from the database and saves the change.
        /// </summary>
        /// <param name="category">The category to delete.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns><c>true</c> when at least one row was deleted; otherwise <c>false</c>.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the delete, for example when other rows still reference the category.
        /// </exception>
        public async Task<bool> DeleteAsync(Category category, CancellationToken cancellationToken)
        {
            this._context.Categories.Remove(category);
            return await this._context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}