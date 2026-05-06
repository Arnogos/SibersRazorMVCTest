namespace SibersRazorMVCTest.Models.ViewModels
{
    // Parameters sent from the filter form on the project list page
    public class ProjectFilterViewModel
    {
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }

        public int? PriorityMin { get; set; }
        public int? PriorityMax { get; set; }

        // Column to sort by: "name", "startdate", "enddate", "priority"
        public string SortBy { get; set; } = "name";

        // "asc" or "desc"
        public string SortOrder { get; set; } = "asc";
    }
}
