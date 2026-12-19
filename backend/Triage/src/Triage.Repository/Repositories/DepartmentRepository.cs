using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;
using Triage.Repository.Data;
using Triage.Repository.Interface;

namespace Triage.Repository.Repositories
{
    /// <summary>
    /// Entity Framework Core implementation of <see cref="IDepartmentRepository"/>.
    /// Handles all database access for <see cref="Department"/> entities.
    /// </summary>
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly TriageDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentRepository"/> class.
        /// </summary>
        /// <param name="context">The database context used to access department data.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        public DepartmentRepository(TriageDbContext context)
        {
            this._context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets all departments ordered by department name.
        /// The query is read-only, so the returned entities are not tracked.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns>A list of all departments, ordered by name. The list is empty when none exist.</returns>
        public async Task<List<Department>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await this._context.Departments
                .AsNoTracking()
                .OrderBy(d => d.DepartmentName)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Gets a single department by its identifier.
        /// The entity is tracked on purpose so that changes made to it can be saved
        /// by <see cref="UpdateAsync"/> or removed by <see cref="DeleteAsync"/>.
        /// </summary>
        /// <param name="id">The identifier of the department to find.</param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns>The matching department, or <c>null</c> when no department has that identifier.</returns>
        public async Task<Department?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await this._context.Departments
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        /// <summary>
        /// Checks whether a department with the given identifier exists.
        /// The query is read-only, so no entities are tracked.
        /// </summary>
        /// <param name="id">The identifier of the department to look for.</param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns><c>true</c> when the department exists; otherwise <c>false</c>.</returns>
        public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await this._context.Departments
                .AsNoTracking()
                .AnyAsync(d => d.Id == id, cancellationToken);
        }

        /// <summary>
        /// Checks whether a department code is already used by another department.
        /// The query is read-only, so no entities are tracked.
        /// </summary>
        /// <param name="departmentCode">The normalized (trimmed, upper-case) department code to look for.</param>
        /// <param name="excludeId">
        /// The identifier of a department to ignore, used when updating so a department does not
        /// conflict with itself. Pass <c>null</c> when creating a new department.
        /// </param>
        /// <param name="cancellationToken">A token used to cancel the database query.</param>
        /// <returns><c>true</c> when another department already uses the code; otherwise <c>false</c>.</returns>
        public async Task<bool> ExistsByCodeAsync(string departmentCode, int? excludeId, CancellationToken cancellationToken)
        {
            return await this._context.Departments
                .AsNoTracking()
                .AnyAsync(d => d.DepartmentCode == departmentCode
                            && (excludeId == null || d.Id != excludeId), cancellationToken);
        }

        /// <summary>
        /// Checks whether a department is referenced by any category or any user.
        /// A department that is in use must not be deleted.
        /// The queries are read-only, so no entities are tracked.
        /// </summary>
        /// <param name="id">The identifier of the department to check.</param>
        /// <param name="cancellationToken">A token used to cancel the database queries.</param>
        /// <returns>
        /// <c>true</c> when at least one category or user references the department; otherwise <c>false</c>.
        /// </returns>
        public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
        {
            var hasCategories = await this._context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.DepartmentId == id, cancellationToken);

            if (hasCategories)
            {
                return true;
            }

            return await this._context.Users
                .AsNoTracking()
                .AnyAsync(u => u.DepartmentId == id, cancellationToken);
        }

        /// <summary>
        /// Adds a new department to the database and saves the change.
        /// </summary>
        /// <param name="department">The department to add.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The saved department, including its database-generated identifier.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the insert, for example when a unique index is violated.
        /// </exception>
        public async Task<Department> AddAsync(Department department, CancellationToken cancellationToken)
        {
            await this._context.Departments.AddAsync(department, cancellationToken);
            await this._context.SaveChangesAsync(cancellationToken);
            return department;
        }

        /// <summary>
        /// Saves the changes made to an existing department.
        /// </summary>
        /// <param name="department">The department that contains the updated values.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The saved department.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the update, for example when a unique index is violated.
        /// </exception>
        public async Task<Department> UpdateAsync(Department department, CancellationToken cancellationToken)
        {
            this._context.Departments.Update(department);
            await this._context.SaveChangesAsync(cancellationToken);
            return department;
        }

        /// <summary>
        /// Removes a department from the database and saves the change.
        /// Callers should check <see cref="IsInUseAsync"/> first.
        /// </summary>
        /// <param name="department">The department to delete.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns><c>true</c> when at least one row was deleted; otherwise <c>false</c>.</returns>
        /// <exception cref="DbUpdateException">
        /// Thrown when the database rejects the delete, for example when other rows still reference the department.
        /// </exception>
        public async Task<bool> DeleteAsync(Department department, CancellationToken cancellationToken)
        {
            this._context.Departments.Remove(department);
            return await this._context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}