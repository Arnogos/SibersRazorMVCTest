using SibersRazorMVCTest.Models;

namespace SibersRazorMVCTest.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Apply pending migrations automatically
            context.Database.EnsureCreated();

            if (context.Employees.Any())
                return; // DB already seeded

            var employees = new[]
            {
                new Employee { FirstName = "Ivan",   LastName = "Ivanov",   Email = "ivanov@example.com" },
                new Employee { FirstName = "Maria",  LastName = "Petrova",  Email = "petrova@example.com" },
                new Employee { FirstName = "Alexei", LastName = "Sidorov",  Email = "sidorov@example.com" },
            };
            context.Employees.AddRange(employees);
            context.SaveChanges();

            var project = new Project
            {
                Name             = "Demo Project",
                CustomerCompany  = "Customer LLC",
                ExecutorCompany  = "Executor LLC",
                ProjectManagerId = employees[0].Id,
                StartDate        = DateTime.Today,
                EndDate          = DateTime.Today.AddMonths(3),
                Priority         = 1
            };
            context.Projects.Add(project);
            context.SaveChanges();

            context.ProjectEmployees.AddRange(
                new ProjectEmployee { ProjectId = project.Id, EmployeeId = employees[1].Id },
                new ProjectEmployee { ProjectId = project.Id, EmployeeId = employees[2].Id }
            );
            context.SaveChanges();
        }
    }
}
