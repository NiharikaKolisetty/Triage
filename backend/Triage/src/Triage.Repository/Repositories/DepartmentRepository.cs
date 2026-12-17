using Microsoft.EntityFrameworkCore;
using Triage.Domain.Models;
using Triage.Repository.Data;
using Triage.Repository.Interface;

namespace Triage.Repository.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly TriageDbContext _context;

        public DepartmentRepository(TriageDbContext context)
        {
            _context = context;
        }

        public async Task<List<Department>> GetDepartmentsAsync(CancellationToken cancellationToken)
        {
            return await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.DepartmentName)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByDeptCodeAsync(string departmentCode, int? excludeId, CancellationToken cancellationToken)
        {
            return await _context.Departments
                .AsNoTracking()
                .AnyAsync(d => d.DepartmentCode == departmentCode
                            && (excludeId == null || d.Id != excludeId), cancellationToken);
        }

        public async Task<Department> AddDepartmentAsync(Department department, CancellationToken cancellationToken)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync(cancellationToken);
            return department;
        }

        public async Task<Department?> GetDepartmentByIdAsync(int id, CancellationToken cancellationToken)
        {
            // Tracked on purpose, so changes are saved by SaveChangesAsync
            return await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<Department> UpdateDepartmentAsync(Department department, CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
            return department;
        }

        public async Task<bool> DeleteDepartmentAsync(Department department, CancellationToken cancellationToken)
        {
            _context.Departments.Remove(department);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}