using Microsoft.EntityFrameworkCore;
using SibersRazorMVCTest.Data;
using SibersRazorMVCTest.Models;

namespace SibersRazorMVCTest.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _db;

        public EmployeeService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
            => await _db.Employees.OrderBy(e => e.LastName).ToListAsync();

        // Used by the AJAX autocomplete endpoint on wizard steps 3 and 4
        public async Task<IEnumerable<Employee>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetAllAsync();

            var lower = query.ToLower();

            return await _db.Employees
                .Where(e =>
                    e.LastName.ToLower().Contains(lower)  ||
                    e.FirstName.ToLower().Contains(lower) ||
                    (e.MiddleName != null && e.MiddleName.ToLower().Contains(lower)) ||
                    e.Email.ToLower().Contains(lower))
                .OrderBy(e => e.LastName)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
            => await _db.Employees.FindAsync(id);

        public async Task CreateAsync(Employee employee)
        {
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _db.Employees.Update(employee);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee is null) return;
            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();
        }
    }
}
