using Triage.Business.Models;

namespace Triage.Business.Interface
{
    /// <summary>
    /// Business operations for departments.
    /// </summary>
    public interface IDepartmentService
    {
        /// <summary>
        /// Gets all departments ordered by name.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The departments.</returns>
        Task<List<DepartmentResponse>> GetDepartmentsAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Creates a department.
        /// </summary>
        /// <param name="model">The department details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The created department, or <c>null</c> when the code already exists.</returns>
        Task<DepartmentResponse?> AddDepartmentAsync(CreateDepartmentModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Updates a department.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="model">The new details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The update outcome and, on success, the updated department.</returns>
        Task<UpdateDepartmentResult> UpdateDepartmentAsync(int id, CreateDepartmentModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a department when it is not in use.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The delete outcome.</returns>
        Task<DeleteDepartmentStatus> DeleteDepartmentAsync(int id, CancellationToken cancellationToken);
    }
}
