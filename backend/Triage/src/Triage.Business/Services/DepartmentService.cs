using System;
using System.Collections.Generic;
using System.Text;
using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Models;
using Triage.Repository.Interface;

namespace Triage.Business.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentResponse>> GetDepartmentsAsync(CancellationToken cancellationToken)
        {
            // Implement the logic to retrieve departments here
            var departments = await _departmentRepository.GetDepartmentsAsync(cancellationToken);
            return departments.Select(d => new DepartmentResponse
            {
                Id = d.Id,
                DepartmentCode = d.DepartmentCode,
                DepartmentName = d.DepartmentName
            }).ToList();
        }

        public async Task<DepartmentResponse?> AddDepartmentAsync(CreateDepartmentModel model, CancellationToken cancellationToken)
        {
            var code = model.DepartmentCode.Trim().ToUpperInvariant();
            var name = model.DepartmentName.Trim();

            if (await _departmentRepository.ExistsByDeptCodeAsync(code, null, cancellationToken))
                return null;

            var department = new Department
            {
                DepartmentCode = code,
                DepartmentName = name,
                DateCreated = DateTime.UtcNow
            };

            var created = await _departmentRepository.AddDepartmentAsync(department, cancellationToken);

            return new DepartmentResponse
            {
                Id = created.Id,
                DepartmentCode = created.DepartmentCode,
                DepartmentName = created.DepartmentName
            };
        }

        public async Task<UpdateDepartmentResult> UpdateDepartmentAsync(int id, CreateDepartmentModel model, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetDepartmentByIdAsync(id, cancellationToken);
            if (department is null)
                return new UpdateDepartmentResult(UpdateDepartmentStatus.NotFound);

            var code = model.DepartmentCode.Trim().ToUpperInvariant();

            // Pass id so the department doesn't conflict with itself
            if (await _departmentRepository.ExistsByDeptCodeAsync(code, id, cancellationToken))
                return new UpdateDepartmentResult(UpdateDepartmentStatus.DuplicateCode);

            department.DepartmentCode = code;
            department.DepartmentName = model.DepartmentName.Trim();

            var updated = await _departmentRepository.UpdateDepartmentAsync(department, cancellationToken);

            return new UpdateDepartmentResult(UpdateDepartmentStatus.Updated, new DepartmentResponse
            {
                Id = updated.Id,
                DepartmentCode = updated.DepartmentCode,
                DepartmentName = updated.DepartmentName
            });
        }

        public async Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetDepartmentByIdAsync(id, cancellationToken);
            if (department is null)
                return false;

            return await _departmentRepository.DeleteDepartmentAsync(department, cancellationToken);
        }
    }
}
