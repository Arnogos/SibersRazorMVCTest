using Microsoft.AspNetCore.Mvc;
using SibersRazorMVCTest.Models;
using SibersRazorMVCTest.Models.ViewModels;
using SibersRazorMVCTest.Services;
using System.Text.Json;

namespace SibersRazorMVCTest.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IEmployeeService _employeeService;

        // Session key used to persist wizard data between steps
        private const string WizardSessionKey = "ProjectWizard";

        public ProjectController(IProjectService projectService, IEmployeeService employeeService)
        {
            _projectService  = projectService;
            _employeeService = employeeService;
        }

        // GET /Project
        public async Task<IActionResult> Index(ProjectFilterViewModel filter)
        {
            var projects = await _projectService.GetAllAsync(filter);
            ViewBag.Filter = filter;
            return View(projects);
        }

        // GET /Project/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project is null) return NotFound();
            return View(project);
        }

        // ---------------------------------------------------------------
        // WIZARD: Create
        // ---------------------------------------------------------------

        // GET /Project/Create  →  starts wizard from step 1
        public IActionResult Create()
        {
            // Clear any previous wizard state from session
            HttpContext.Session.Remove(WizardSessionKey);
            return View("Wizard/Step1", new ProjectCreateViewModel());
        }

        // POST /Project/Wizard/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult WizardStep1(ProjectCreateViewModel vm)
        {
            // Validate only the fields that belong to step 1
            ModelState.Remove(nameof(vm.CustomerCompany));
            ModelState.Remove(nameof(vm.ExecutorCompany));

            if (!ModelState.IsValid)
                return View("Wizard/Step1", vm);

            // Load existing wizard state and merge step 1 data
            var wizard = LoadWizard() ?? new ProjectCreateViewModel();
            wizard.Name      = vm.Name;
            wizard.StartDate = vm.StartDate;
            wizard.EndDate   = vm.EndDate;
            wizard.Priority  = vm.Priority;
            SaveWizard(wizard);

            return View("Wizard/Step2", wizard);
        }

        // POST /Project/Wizard/2
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WizardStep2(ProjectCreateViewModel vm)
        {
            ModelState.Remove(nameof(vm.Name));

            if (!ModelState.IsValid)
                return View("Wizard/Step2", vm);

            var wizard = LoadWizard() ?? new ProjectCreateViewModel();
            wizard.CustomerCompany = vm.CustomerCompany;
            wizard.ExecutorCompany = vm.ExecutorCompany;
            SaveWizard(wizard);

            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View("Wizard/Step3", wizard);
        }

        // POST /Project/Wizard/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WizardStep3(ProjectCreateViewModel vm)
        {
            var wizard = LoadWizard() ?? new ProjectCreateViewModel();
            wizard.ProjectManagerId = vm.ProjectManagerId;
            SaveWizard(wizard);

            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View("Wizard/Step4", wizard);
        }

        // POST /Project/Wizard/4
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult WizardStep4(ProjectCreateViewModel vm)
        {
            var wizard = LoadWizard() ?? new ProjectCreateViewModel();
            wizard.SelectedEmployeeIds = vm.SelectedEmployeeIds;
            SaveWizard(wizard);

            return View("Wizard/Step5", wizard);
        }

        // POST /Project/Wizard/5  →  final step, saves everything
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WizardStep5(List<IFormFile> files)
        {
            var wizard = LoadWizard();
            if (wizard is null) return RedirectToAction(nameof(Create));

            // Save uploaded files to wwwroot/uploads
            var savedPaths = new List<string>();
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsDir);

            foreach (var file in files.Where(f => f.Length > 0))
            {
                var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var fullPath   = Path.Combine(uploadsDir, uniqueName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);

                savedPaths.Add(uniqueName);
            }

            wizard.UploadedFileNames = savedPaths;

            await _projectService.CreateAsync(wizard, savedPaths);

            // Clear wizard state after successful save
            HttpContext.Session.Remove(WizardSessionKey);

            TempData["Success"] = "Project created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Edit
        // ---------------------------------------------------------------

        // GET /Project/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project is null) return NotFound();

            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View(project);
        }

        // POST /Project/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project, List<int> selectedEmployeeIds)
        {
            if (id != project.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Employees = await _employeeService.GetAllAsync();
                return View(project);
            }

            await _projectService.UpdateAsync(project, selectedEmployeeIds);
            TempData["Success"] = "Project updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Delete
        // ---------------------------------------------------------------

        // GET /Project/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project is null) return NotFound();
            return View(project);
        }

        // POST /Project/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _projectService.DeleteAsync(id);
            TempData["Success"] = "Project deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // AJAX: employee search (used by autocomplete on wizard steps 3 & 4)
        // GET /Project/SearchEmployees?query=ivan
        // Returns: [ { id, fullName }, ... ]
        // ---------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> SearchEmployees(string query)
        {
            var employees = await _employeeService.SearchAsync(query);

            var result = employees.Select(e => new
            {
                id       = e.Id,
                fullName = e.FullName
            });

            return Json(result);
        }

        // ---------------------------------------------------------------
        // Session helpers
        // ---------------------------------------------------------------

        private ProjectCreateViewModel? LoadWizard()
        {
            var json = HttpContext.Session.GetString(WizardSessionKey);
            return json is null
                ? null
                : JsonSerializer.Deserialize<ProjectCreateViewModel>(json);
        }

        private void SaveWizard(ProjectCreateViewModel vm)
        {
            HttpContext.Session.SetString(WizardSessionKey, JsonSerializer.Serialize(vm));
        }
    }
}
