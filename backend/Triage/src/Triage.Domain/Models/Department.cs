namespace Triage.Domain.Models
{
    /// <summary>
    /// Represents a department that handles tickets.
    /// </summary>
    public class Department
    {
        /// <summary>
        /// Gets or sets the unique identifier of the department.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code of the department (stored in upper case).
        /// </summary>
        public string DepartmentCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        public string DepartmentName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC timestamp when the department was created.
        /// </summary>
        public DateTime DateCreated { get; set; }
    }
}
