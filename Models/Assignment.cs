using System.ComponentModel.DataAnnotations;

namespace ManagementSystemApp.Models;

public class Assignment
{
    public int Id { get; set; }

    // link to the specific Project↔Worker row
    public int ProjectWorkerId { get; set; }
    public ProjectWorker ProjectWorker { get; set; } = default!;

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    // optional deadline
    public DateTime? DueAt { get; set; }

    // simple workflow
    [Required, StringLength(20)]
    public string Status { get; set; } = "Assigned"; // Assigned, InProgress, Done, Blocked

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}