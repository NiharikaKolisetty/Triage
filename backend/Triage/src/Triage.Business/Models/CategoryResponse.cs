using System.Runtime.Serialization;

namespace Triage.Business.Models
{
    /// <summary>
    /// Represents a category returned by the API.
    /// </summary>
    [DataContract]
    public class CategoryResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the category.
        /// </summary>
        [DataMember(Name = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique code of the category.
        /// </summary>
        [DataMember(Name = "categoryCode")]
        public string CategoryCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the category.
        /// </summary>
        [DataMember(Name = "categoryName")]
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the owning department.
        /// </summary>
        [DataMember(Name = "departmentId")]
        public int DepartmentId { get; set; }


        [DataMember(Name = "dateCreated")]
        public DateTime DateCreated { get; set; }
    }
}
