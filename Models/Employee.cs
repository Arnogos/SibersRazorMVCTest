using System.ComponentModel.DataAnnotations;

namespace SibersRazorMVCTest.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Field is required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Field is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        // Navigation: projects where this employee is a manager
        public ICollection<Project> ManagedProjects { get; set; } = new List<Project>();

        // Navigation: junction table entries (many-to-many with Project)
        public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();

        [Display(Name = "Full Name")]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}
