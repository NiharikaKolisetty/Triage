namespace Triage.Business.Models
{
    /// <summary>
    /// Possible outcomes of creating a category.
    /// </summary>
    public enum AddCategoryStatus
    {
        /// <summary>The category was created.</summary>
        Created,

        /// <summary>Another category already uses the code.</summary>
        DuplicateCode,

        /// <summary>The department does not exist.</summary>
        DepartmentNotFound
    }

    /// <summary>
    /// Result of creating a category.
    /// </summary>
    /// <param name="Status">The outcome.</param>
    /// <param name="Category">The created category when the outcome is <see cref="AddCategoryStatus.Created"/>.</param>
    public record AddCategoryResult(AddCategoryStatus Status, CategoryResponse? Category = null);
}
