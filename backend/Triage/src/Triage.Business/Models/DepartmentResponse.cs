using System.Runtime.Serialization;

namespace Triage.Business.Models
{
    /// <summary>
    /// Represents a department returned by the API.
    /// </summary>
    [DataContract]
    public class DepartmentResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the department.
        /// </summary>
        [DataMember(Name = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code of the department.
        /// </summary>
        [DataMember(Name = "departmentCode")]
        public string DepartmentCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        [DataMember(Name = "departmentName")]
        public string DepartmentName { get; set; } = string.Empty;

        [DataMember(Name = "dateCreated")]
        public DateTime DateCreated { get; set; }
    }
}
