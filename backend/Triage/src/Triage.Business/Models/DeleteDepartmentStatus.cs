namespace Triage.Business.Models
{
    /// <summary>
    /// Possible outcomes of deleting a department.
    /// </summary>
    public enum DeleteDepartmentStatus
    {
        /// <summary>The department was deleted.</summary>
        Deleted,

        /// <summary>The department does not exist.</summary>
        NotFound,

        /// <summary>The department is referenced by categories or users and cannot be deleted.</summary>
        InUse
    }
}
