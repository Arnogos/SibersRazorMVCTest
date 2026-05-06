using SibersRazorMVCTest.Models;
using SibersRazorMVCTest.Models.ViewModels;

namespace SibersRazorMVCTest.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetAllAsync(ProjectFilterViewModel filter);
        Task<Project?> GetByIdAsync(int id);
        Task CreateAsync(ProjectCreateViewModel vm, List<string> savedFilePaths);
        Task UpdateAsync(Project project, List<int> employeeIds);
        Task DeleteAsync(int id);
        Task AddEmployeeAsync(int projectId, int employeeId);
        Task RemoveEmployeeAsync(int projectId, int employeeId);
    }
}
