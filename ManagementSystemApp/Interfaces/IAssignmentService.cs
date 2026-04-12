namespace ManagementSystemApp.Interfaces;
using ManagementSystemApp.Models;

public interface IAssignmentService
{
    ProjectWorker? GetProjectWorker(int projectId, int workerId);
    ProjectWorker? GetProjectWorkerById(int projectWorkerId);
    
    List<Assignment> GetAssignments(int projectWorkerId);
    
    Assignment? GetAssignmentWithRelations(int id);

    void CreateAssignment(Assignment assignment);

    void UpdateAssignment(Assignment updated);

    void DeleteAssignment(int id);
}