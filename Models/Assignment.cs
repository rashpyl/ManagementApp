using System.ComponentModel.DataAnnotations;

namespace ManagementSystemApp.Models;

public class Assignment
{
    public int Id { get; set; }

    public int ProjectWorkerId { get; set; }
    public ProjectWorker ProjectWorker { get; set; } = default!;

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime? DueAt { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Assigned";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}