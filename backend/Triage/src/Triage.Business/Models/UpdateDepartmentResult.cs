namespace Triage.Business.Models
{
    public enum UpdateDepartmentStatus
    {
        Updated,
        NotFound,
        DuplicateCode
    }

    public record UpdateDepartmentResult(
        UpdateDepartmentStatus Status,
        DepartmentResponse? Department = null);
}