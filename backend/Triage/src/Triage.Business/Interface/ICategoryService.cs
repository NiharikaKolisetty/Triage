using Triage.Business.Models;

namespace Triage.Business.Interface
{
    /// <summary>
    /// Business operations for categories.
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Gets all categories ordered by name.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The categories.</returns>
        Task<List<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Creates a category.
        /// </summary>
        /// <param name="model">The category details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The create outcome and, on success, the created category.</returns>
        Task<AddCategoryResult> AddCategoryAsync(CreateCategoryModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Updates a category.
        /// </summary>
        /// <param name="id">The category identifier.</param>
        /// <param name="model">The new details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The update outcome and, on success, the updated category.</returns>
        Task<UpdateCategoryResult> UpdateCategoryAsync(int id, CreateCategoryModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a category.
        /// </summary>
        /// <param name="id">The category identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when deleted; <c>false</c> when the category does not exist.</returns>
        Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken);
    }
}
