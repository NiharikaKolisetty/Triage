using System;
using System.Collections.Generic;
using System.Text;
using Triage.Business.Models;

namespace Triage.Business.Interface
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponse>> GetDepartmentsAsync(CancellationToken cancellationToken);

        // Returns null when the department code already exists
        Task<DepartmentResponse?> AddDepartmentAsync(CreateDepartmentModel model, CancellationToken cancellationToken);

        Task<UpdateDepartmentResult> UpdateDepartmentAsync(int id, CreateDepartmentModel model, CancellationToken cancellationToken);

        Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken);
    }
}
