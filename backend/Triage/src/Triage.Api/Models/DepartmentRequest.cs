using System.Runtime.Serialization;

namespace Triage.Api.Models
{
    /// <summary>
    /// Represents the request model for creating or updating a department.
    /// </summary>
    [DataContract]
    public class DepartmentRequest
    {
        /// <summary>
        /// Gets or sets the unique code of the department.
        /// </summary>
        [DataMember(Name = "departmentCode")]
        public string DepartmentCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        [DataMember(Name = "departmentName")]
        public string DepartmentName { get; set; } = null!;
    }
}
