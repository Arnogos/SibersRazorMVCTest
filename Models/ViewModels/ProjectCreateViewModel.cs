using System.ComponentModel.DataAnnotations;

namespace SibersRazorMVCTest.Models.ViewModels
{
    // Holds all data collected across the 5 wizard steps.
    // The full object is serialized to JSON and stored in Session between steps.
    public class ProjectCreateViewModel
    {
        // --- Step 1 ---
        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Project Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Field is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Field is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);

        [Required(ErrorMessage = "Field is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Priority must be a positive number")]
        [Display(Name = "Priority")]
        public int Priority { get; set; } = 1;

        // --- Step 2 ---
        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Customer Company")]
        public string CustomerCompany { get; set; } = string.Empty;

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Executor Company")]
        public string ExecutorCompany { get; set; } = string.Empty;

        // --- Step 3 ---
        [Display(Name = "Project Manager")]
        public int? ProjectManagerId { get; set; }

        // --- Step 4 ---
        // IDs of selected employees (participants)
        public List<int> SelectedEmployeeIds { get; set; } = new();

        // --- Step 5 ---
        // Names of uploaded files (stored as temp paths or just names for display)
        public List<string> UploadedFileNames { get; set; } = new();
    }
}
