using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManagementSystemApp.Models.ViewModels
{
    public class ProjectUpsertViewModel
    {
        public int Id { get; set; } // 0 for Create, >0 for Edit

        // Project fields
        [Required] public string Name { get; set; } = string.Empty;

        [Range(0, 9999999999.99)]
        public decimal Budget { get; set; }

        [Required, StringLength(3)]
        public string Currency { get; set; } = "CZK";

        [Required]
        public string Status { get; set; } = "Planned";

        public DateTime? StartDate { get; set; }

        public DateTime? Deadline { get; set; }

        // Leader (required)
        [Required]
        public int? LeaderId { get; set; }

        // Project workers (optional, multiselect)
        public List<int> SelectedWorkerIds { get; set; } = new();

        // For dropdowns
        public List<SelectListItem> WorkerOptions { get; set; } = new();
    }
}