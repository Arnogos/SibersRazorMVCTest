using Microsoft.AspNetCore.Mvc;
using SibersRazorMVCTest.Models;
using SibersRazorMVCTest.Services;

namespace SibersRazorMVCTest.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET /Employee
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllAsync();
            return View(employees);
        }

        // GET /Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee is null) return NotFound();
            return View(employee);
        }

        // GET /Employee/Create
        public IActionResult Create() => View();

        // POST /Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            await _employeeService.CreateAsync(employee);
            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee is null) return NotFound();
            return View(employee);
        }

        // POST /Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(employee);

            await _employeeService.UpdateAsync(employee);
            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Employee/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee is null) return NotFound();
            return View(employee);
        }

        // POST /Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _employeeService.DeleteAsync(id);
            TempData["Success"] = "Employee deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
