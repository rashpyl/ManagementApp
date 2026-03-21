using System.ComponentModel.DataAnnotations;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManagementSystemApp.Models.ViewModels
{
    public class ProjectCreateViewModel
    {
        // Project fields
        [Required] public string Name { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        [Required] public string Status { get; set; } = "Planned";

        // Leader (single select)
        public int? LeaderId { get; set; }

        // Other workers (multi-select)
        public List<int> SelectedWorkerIds { get; set; } = new();

        // For dropdowns
        public List<SelectListItem> WorkerOptions { get; set; } = new();
    }
}