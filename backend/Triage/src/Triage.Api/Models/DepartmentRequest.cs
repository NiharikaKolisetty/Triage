using System.ComponentModel.DataAnnotations;

namespace Triage.Api.Models
{
    public class DepartmentRequest
    {
        [Required(ErrorMessage = "Department code is required.")]
        [StringLength(20)]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Code can contain only letters, numbers, - and _.")]
        public string DepartmentCode { get; set; } = null!;

        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100)]
        public string DepartmentName { get; set; } = null!;
    }
}