using System.ComponentModel.DataAnnotations;

namespace Triage.Api.Models
{
    public class CategoryRequest
    {
        [Required(ErrorMessage = "Category code is required.")]
        [StringLength(20)]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Code can contain only letters, numbers, - and _.")]
        public string CategoryCode { get; set; } = null!;

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100)]
        public string CategoryName { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }
    }
}