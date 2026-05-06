using Microsoft.EntityFrameworkCore;
using SibersRazorMVCTest.Data;
using SibersRazorMVCTest.Models;
using SibersRazorMVCTest.Models.ViewModels;

namespace SibersRazorMVCTest.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _db;

        public ProjectService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Project>> GetAllAsync(ProjectFilterViewModel filter)
        {
            var query = _db.Projects
                .Include(p => p.ProjectManager)
                .Include(p => p.ProjectEmployees)
                    .ThenInclude(pe => pe.Employee)
                .AsQueryable();

            // --- Filtering ---
            if (filter.StartDateFrom.HasValue)
                query = query.Where(p => p.StartDate >= filter.StartDateFrom.Value);

            if (filter.StartDateTo.HasValue)
                query = query.Where(p => p.StartDate <= filter.StartDateTo.Value);

            if (filter.PriorityMin.HasValue)
                query = query.Where(p => p.Priority >= filter.PriorityMin.Value);

            if (filter.PriorityMax.HasValue)
                query = query.Where(p => p.Priority <= filter.PriorityMax.Value);

            // --- Sorting ---
            query = (filter.SortBy?.ToLower(), filter.SortOrder?.ToLower()) switch
            {
                ("startdate", "desc") => query.OrderByDescending(p => p.StartDate),
                ("startdate", _) => query.OrderBy(p => p.StartDate),
                ("enddate", "desc") => query.OrderByDescending(p => p.EndDate),
                ("enddate", _) => query.OrderBy(p => p.EndDate),
                ("priority", "desc") => query.OrderByDescending(p => p.Priority),
                ("priority", _) => query.OrderBy(p => p.Priority),
                ("name", "desc") => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Name),
            };

            return await query.ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _db.Projects
                .Include(p => p.ProjectManager)
                .Include(p => p.ProjectEmployees)
                    .ThenInclude(pe => pe.Employee)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreateAsync(ProjectCreateViewModel vm, List<string> savedFilePaths)
        {
            // ProjectManagerId must reference a real employee.
            // Fall back to the first employee if none was selected in step 3.
            int managerId = vm.ProjectManagerId ?? 0;
            if (managerId == 0)
            {
                var first = await _db.Employees.OrderBy(e => e.Id).FirstOrDefaultAsync();
                managerId = first?.Id ?? throw new InvalidOperationException(
                    "Cannot create a project: no employees exist in the database.");
            }

            var project = new Project
            {
                Name = vm.Name,
                CustomerCompany = vm.CustomerCompany,
                ExecutorCompany = vm.ExecutorCompany,
                ProjectManagerId = managerId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                Priority = vm.Priority
            };

            _db.Projects.Add(project);
            await _db.SaveChangesAsync(); // save first to get the generated project Id

            // Link selected employees; Distinct() prevents duplicate junction rows
            foreach (var empId in vm.SelectedEmployeeIds.Distinct())
            {
                _db.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = project.Id,
                    EmployeeId = empId
                });
            }

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project, List<int> employeeIds)
        {
            _db.Projects.Update(project);

            // Replace the existing employee list with the new one
            var existing = _db.ProjectEmployees.Where(pe => pe.ProjectId == project.Id);
            _db.ProjectEmployees.RemoveRange(existing);

            foreach (var empId in employeeIds)
            {
                _db.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = project.Id,
                    EmployeeId = empId
                });
            }

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _db.Projects.FindAsync(id);
            if (project is null) return;

            // Junction rows are removed automatically due to cascade on the junction table
            _db.Projects.Remove(project);
            await _db.SaveChangesAsync();
        }

        public async Task AddEmployeeAsync(int projectId, int employeeId)
        {
            // Avoid duplicates
            var exists = await _db.ProjectEmployees
                .AnyAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId);

            if (!exists)
            {
                _db.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = projectId,
                    EmployeeId = employeeId
                });
                await _db.SaveChangesAsync();
            }
        }

        public async Task RemoveEmployeeAsync(int projectId, int employeeId)
        {
            var record = await _db.ProjectEmployees
                .FirstOrDefaultAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId);

            if (record is not null)
            {
                _db.ProjectEmployees.Remove(record);
                await _db.SaveChangesAsync();
            }
        }
    }
}
