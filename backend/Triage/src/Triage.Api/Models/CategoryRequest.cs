using System.Runtime.Serialization;

namespace Triage.Api.Models
{
    /// <summary>
    /// Represents the request model for creating or updating a category.
    /// </summary>
    [DataContract]
    public class CategoryRequest
    {
        /// <summary>
        /// Gets or sets the unique code of the category.
        /// </summary>
        [DataMember(Name = "categoryCode")]
        public string CategoryCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the name of the category.
        /// </summary>
        [DataMember(Name = "categoryName")]
        public string CategoryName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the identifier of the department associated with the category.
        /// </summary>
        [DataMember(Name = "departmentId")]
        public int DepartmentId { get; set; }
    }
}
