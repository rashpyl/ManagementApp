namespace ManagementSystemApp.Models;

public class WorkLog
{
    public int Id { get; set; }

    public int ProjectWorkerId { get; set; }
    public ProjectWorker ProjectWorker { get; set; }

    public DateTime Date { get; set; }

    public double Hours { get; set; }

    public string? Description { get; set; }
}