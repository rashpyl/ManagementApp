using ManagementSystemApp.Data;
using ManagementSystemApp.Interfaces;
using ManagementSystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ManagementSystemApp.Services;

public class AssignmentService : IAssignmentService
{
    private readonly ApplicationDbContext _context;

    public AssignmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public ProjectWorker? GetProjectWorker(int projectId, int workerId)
    {
        return _context.ProjectWorkers
            .Include(x => x.Project)
            .Include(x => x.Worker)
            .FirstOrDefault(x => x.ProjectId == projectId && x.WorkerId == workerId);
    }

    public ProjectWorker? GetProjectWorkerById(int projectWorkerId)
    {
        return _context.ProjectWorkers
            .Include(x => x.Project)
            .Include(x => x.Worker)
            .FirstOrDefault(x => x.Id == projectWorkerId);
    }

    public List<Assignment> GetAssignments(int projectWorkerId)
    {
        return _context.Assignments
            .Where(a => a.ProjectWorkerId == projectWorkerId)
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }

    public Assignment? GetAssignmentWithRelations(int id)
    {
        return _context.Assignments
            .Include(a => a.ProjectWorker).ThenInclude(pw => pw.Project)
            .Include(a => a.ProjectWorker).ThenInclude(pw => pw.Worker)
            .FirstOrDefault(a => a.Id == id);
    }

    public void CreateAssignment(Assignment assignment)
    {
        _context.Assignments.Add(assignment);
        _context.SaveChanges();
    }

    public void UpdateAssignment(Assignment updated)
    {
        var assignment = _context.Assignments
            .Include(a => a.ProjectWorker)
            .FirstOrDefault(a => a.Id == updated.Id);

        if (assignment == null)
            throw new Exception("Assignment not found");

        assignment.Title = updated.Title;
        assignment.Description = updated.Description;
        assignment.DueAt = updated.DueAt;
        assignment.Status = updated.Status;

        _context.SaveChanges();
    }

    public void DeleteAssignment(int id)
    {
        var assignment = _context.Assignments
            .Include(a => a.ProjectWorker)
            .FirstOrDefault(a => a.Id == id);

        if (assignment == null)
            throw new Exception("Assignment not found");

        _context.Assignments.Remove(assignment);
        _context.SaveChanges();
    }
    
    public List<WorkLog> GetLogsForWorker(int workerId)
    {
        return _context.WorkLogs
            .Include(w => w.ProjectWorker)
            .ThenInclude(pw => pw.Project)
            .Where(w => w.ProjectWorker.WorkerId == workerId)
            .OrderByDescending(w => w.Date)
            .ToList();
    }
}