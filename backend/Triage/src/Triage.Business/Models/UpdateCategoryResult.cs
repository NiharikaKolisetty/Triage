namespace Triage.Business.Models
{
    /// <summary>
    /// Possible outcomes of updating a category.
    /// </summary>
    public enum UpdateCategoryStatus
    {
        /// <summary>The category was updated.</summary>
        Updated,

        /// <summary>The category does not exist.</summary>
        NotFound,

        /// <summary>The department does not exist.</summary>
        DepartmentNotFound,

        /// <summary>Another category already uses the code.</summary>
        DuplicateCode
    }

    /// <summary>
    /// Result of updating a category.
    /// </summary>
    /// <param name="Status">The outcome.</param>
    /// <param name="Category">The updated category when the outcome is <see cref="UpdateCategoryStatus.Updated"/>.</param>
    public record UpdateCategoryResult(UpdateCategoryStatus Status, CategoryResponse? Category = null);
}
