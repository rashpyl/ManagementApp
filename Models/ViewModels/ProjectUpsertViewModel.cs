using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManagementSystemApp.Models.ViewModels
{
    public class ProjectUpsertViewModel
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = string.Empty;

        [Range(0, 9999999999.99)]
        public decimal Budget { get; set; }

        [Required, StringLength(3)]
        public string Currency { get; set; } = "CZK";

        [Required]
        public string Status { get; set; } = "Planned";

        public DateTime? StartDate { get; set; }

        public DateTime? Deadline { get; set; }

        [Required]
        public int? LeaderId { get; set; }

        public List<int> SelectedWorkerIds { get; set; } = new();

        public List<SelectListItem> WorkerOptions { get; set; } = new();
    }
}