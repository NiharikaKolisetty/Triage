namespace Triage.Domain.Models
{
    /// <summary>
    /// Represents a ticket category that belongs to a department.
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Gets or sets the unique identifier of the category.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code of the category (stored in upper case).
        /// </summary>
        public string CategoryCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the category.
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the department the category belongs to.
        /// </summary>
        public int DepartmentId { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the category was created.
        /// </summary>
        public DateTime DateCreated { get; set; }
    }
}
