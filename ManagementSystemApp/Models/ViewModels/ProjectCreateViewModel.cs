using System.ComponentModel.DataAnnotations;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManagementSystemApp.Models.ViewModels
{
    public class ProjectCreateViewModel
    {
        [Required] public string Name { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        [Required] public string Status { get; set; } = "Planned";

        public int? LeaderId { get; set; }

        public List<int> SelectedWorkerIds { get; set; } = new();

        public List<SelectListItem> WorkerOptions { get; set; } = new();
    }
}