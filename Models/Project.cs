using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementSystemApp.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Column(TypeName = "decimal(12,2)")]
    public decimal Budget { get; set; }
    
    [Required, StringLength(3)]
    public string Currency { get; set; } = "CZK";

    [Required]
    public string Status { get; set; } = "Planned"; // Planned, Active, Completed, On Hold

    public DateTime? StartDate { get; set; }

    public DateTime? Deadline { get; set; }
    
    // Leader
    public int? LeaderId { get; set; }
    public Worker? Leader { get; set; }

    // Navigation: Workers in this project
    public List<ProjectWorker> ProjectWorkers { get; set; } = new();
}