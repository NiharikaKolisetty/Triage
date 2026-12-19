namespace Triage.Business.Models
{
    /// <summary>
    /// Input for creating or updating a category.
    /// </summary>
    public class CreateCategoryModel
    {
        /// <summary>Gets or sets the category code.</summary>
        public string CategoryCode { get; set; } = string.Empty;

        /// <summary>Gets or sets the category name.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Gets or sets the identifier of the owning department.</summary>
        public int DepartmentId { get; set; }
    }
}
