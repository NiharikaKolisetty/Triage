using System;
using System.Collections.Generic;
using System.Text;
using Triage.Domain.Models;

namespace Triage.Repository.Interface
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetDepartmentsAsync(CancellationToken cancellationToken);
        Task<bool> ExistsByDeptCodeAsync(string departmentCode, int? excludeId, CancellationToken cancellationToken);
        Task<Department> AddDepartmentAsync(Department department, CancellationToken cancellationToken);

        Task<Department?> GetDepartmentByIdAsync(int id, CancellationToken cancellationToken);

        Task<Department> UpdateDepartmentAsync(Department department, CancellationToken cancellationToken);

        Task<bool> DeleteDepartmentAsync(Department department, CancellationToken cancellationToken);
    }
}
