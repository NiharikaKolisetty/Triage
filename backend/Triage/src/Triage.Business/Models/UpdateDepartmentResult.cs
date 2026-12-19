namespace Triage.Business.Models
{
    /// <summary>
    /// Possible outcomes of updating a department.
    /// </summary>
    public enum UpdateDepartmentStatus
    {
        /// <summary>The department was updated.</summary>
        Updated,

        /// <summary>The department does not exist.</summary>
        NotFound,

        /// <summary>Another department already uses the code.</summary>
        DuplicateCode
    }

    /// <summary>
    /// Result of updating a department.
    /// </summary>
    /// <param name="Status">The outcome.</param>
    /// <param name="Department">The updated department when the outcome is <see cref="UpdateDepartmentStatus.Updated"/>.</param>
    public record UpdateDepartmentResult(
        UpdateDepartmentStatus Status,
        DepartmentResponse? Department = null);
}
