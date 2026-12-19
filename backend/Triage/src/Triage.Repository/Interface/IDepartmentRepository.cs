using Triage.Domain.Models;

namespace Triage.Repository.Interface
{
    /// <summary>
    /// Data access for <see cref="Department"/> entities.
    /// </summary>
    public interface IDepartmentRepository
    {
        /// <summary>
        /// Gets all departments ordered by name (read-only).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The departments.</returns>
        Task<List<Department>> GetAllAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Gets a department by identifier. The entity is tracked so it can be updated or deleted.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The department, or <c>null</c> when not found.</returns>
        Task<Department?> GetByIdAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Checks whether a department with the identifier exists.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when it exists.</returns>
        Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Checks whether a department code is already used.
        /// </summary>
        /// <param name="departmentCode">The normalized code.</param>
        /// <param name="excludeId">A department identifier to ignore (used when updating), or <c>null</c>.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when the code is used by another department.</returns>
        Task<bool> ExistsByCodeAsync(string departmentCode, int? excludeId, CancellationToken cancellationToken);

        /// <summary>
        /// Checks whether any category or user references the department.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when the department is referenced.</returns>
        Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a department.
        /// </summary>
        /// <param name="department">The department to add.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The saved department.</returns>
        Task<Department> AddAsync(Department department, CancellationToken cancellationToken);

        /// <summary>
        /// Saves changes to a department.
        /// </summary>
        /// <param name="department">The department to update.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The saved department.</returns>
        Task<Department> UpdateAsync(Department department, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a department.
        /// </summary>
        /// <param name="department">The department to delete.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when a row was deleted.</returns>
        Task<bool> DeleteAsync(Department department, CancellationToken cancellationToken);
    }
}
