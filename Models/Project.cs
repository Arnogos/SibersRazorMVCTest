using System.ComponentModel.DataAnnotations;

namespace SibersRazorMVCTest.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Project Name")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Customer Company")]
        public string CustomerCompany { get; set; } = string.Empty;

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Executor Company")]
        public string ExecutorCompany { get; set; } = string.Empty;

        [Display(Name = "Project Manager")]
        public int ProjectManagerId { get; set; }
        public Employee? ProjectManager { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Priority must be a positive number")]
        [Display(Name = "Priority")]
        public int Priority { get; set; }

        // Navigation: junction table entries (many-to-many with Employee)
        public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
    }
}
