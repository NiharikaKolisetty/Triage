using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Models;
using Triage.Repository.Interface;

namespace Triage.Business.Services
{
    /// <summary>
    /// Implements the business rules for departments.
    /// Contains the business rules only; it returns results and statuses, never HTTP responses.
    /// </summary>
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentService"/> class.
        /// </summary>
        /// <param name="departmentRepository">The repository used to read and save departments.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="departmentRepository"/> is null.</exception>
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            this._departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
        }

        /// <summary>
        /// Gets all departments ordered by name.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The list of departments. The list is empty when none exist.</returns>
        public async Task<List<DepartmentResponse>> GetDepartmentsAsync(CancellationToken cancellationToken)
        {
            var departments = await this._departmentRepository.GetAllAsync(cancellationToken);
            return departments.Select(ToResponse).ToList();
        }

        /// <summary>
        /// Creates a department. The code must not already be used.
        /// The code is trimmed and stored in upper case; the name is trimmed.
        /// </summary>
        /// <param name="model">The department details.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The created department, or <c>null</c> when the code is already used.</returns>
        public async Task<DepartmentResponse?> AddDepartmentAsync(CreateDepartmentModel model, CancellationToken cancellationToken)
        {
            var code = model.DepartmentCode.Trim().ToUpperInvariant();

            if (await this._departmentRepository.ExistsByCodeAsync(code, null, cancellationToken))
            {
                return null;
            }

            var department = new Department
            {
                DepartmentCode = code,
                DepartmentName = model.DepartmentName.Trim(),
                DateCreated = DateTime.UtcNow
            };

            var created = await this._departmentRepository.AddAsync(department, cancellationToken);
            return ToResponse(created);
        }

        /// <summary>
        /// Updates a department. The department must exist and the code must not be used by another department.
        /// </summary>
        /// <param name="id">The identifier of the department to update.</param>
        /// <param name="model">The new department details.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// An <see cref="UpdateDepartmentResult"/> with <see cref="UpdateDepartmentStatus.Updated"/> and the updated department,
        /// <see cref="UpdateDepartmentStatus.NotFound"/> when the department does not exist,
        /// or <see cref="UpdateDepartmentStatus.DuplicateCode"/> when another department uses the code.
        /// </returns>
        public async Task<UpdateDepartmentResult> UpdateDepartmentAsync(int id, CreateDepartmentModel model, CancellationToken cancellationToken)
        {
            var department = await this._departmentRepository.GetByIdAsync(id, cancellationToken);
            if (department is null)
            {
                return new UpdateDepartmentResult(UpdateDepartmentStatus.NotFound);
            }

            var code = model.DepartmentCode.Trim().ToUpperInvariant();

            // Pass id so the department doesn't conflict with itself.
            if (await this._departmentRepository.ExistsByCodeAsync(code, id, cancellationToken))
            {
                return new UpdateDepartmentResult(UpdateDepartmentStatus.DuplicateCode);
            }

            department.DepartmentCode = code;
            department.DepartmentName = model.DepartmentName.Trim();

            var updated = await this._departmentRepository.UpdateAsync(department, cancellationToken);
            return new UpdateDepartmentResult(UpdateDepartmentStatus.Updated, ToResponse(updated));
        }

        /// <summary>
        /// Deletes a department. A department that is still referenced by categories or users cannot be deleted.
        /// </summary>
        /// <param name="id">The identifier of the department to delete.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// <see cref="DeleteDepartmentStatus.Deleted"/> when the department was deleted,
        /// <see cref="DeleteDepartmentStatus.NotFound"/> when it does not exist,
        /// or <see cref="DeleteDepartmentStatus.InUse"/> when categories or users still reference it.
        /// </returns>
        public async Task<DeleteDepartmentStatus> DeleteDepartmentAsync(int id, CancellationToken cancellationToken)
        {
            var department = await this._departmentRepository.GetByIdAsync(id, cancellationToken);
            if (department is null)
            {
                return DeleteDepartmentStatus.NotFound;
            }

            if (await this._departmentRepository.IsInUseAsync(id, cancellationToken))
            {
                return DeleteDepartmentStatus.InUse;
            }

            var deleted = await this._departmentRepository.DeleteAsync(department, cancellationToken);
            return deleted ? DeleteDepartmentStatus.Deleted : DeleteDepartmentStatus.NotFound;
        }

        /// <summary>
        /// Maps a department entity to its response model.
        /// </summary>
        /// <param name="department">The department entity.</param>
        /// <returns>The response model.</returns>
        private static DepartmentResponse ToResponse(Department department) => new()
        {
            Id = department.Id,
            DepartmentCode = department.DepartmentCode,
            DepartmentName = department.DepartmentName
        };
    }
}