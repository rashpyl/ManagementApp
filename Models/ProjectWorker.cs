using System.ComponentModel.DataAnnotations;

namespace ManagementSystemApp.Models;

public class ProjectWorker
{
    public int Id { get; set; }

    public int WorkerId { get; set; }
    public Worker Worker { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; }

    public DateTime ApplyDate { get; set; } = DateTime.Now;
    
    public string Task { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Progress { get; set; } = "Not Started";

    public DateTime? Deadline { get; set; }

    public int? Salary  { get; set; }
    
    public List<WorkLog> WorkLogs { get; set; } = new();
}