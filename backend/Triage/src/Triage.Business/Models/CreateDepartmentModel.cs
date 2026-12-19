namespace Triage.Business.Models
{
    /// <summary>
    /// Input for creating or updating a department.
    /// </summary>
    public class CreateDepartmentModel
    {
        /// <summary>Gets or sets the department code.</summary>
        public string DepartmentCode { get; set; } = string.Empty;

        /// <summary>Gets or sets the department name.</summary>
        public string DepartmentName { get; set; } = string.Empty;
    }
}
