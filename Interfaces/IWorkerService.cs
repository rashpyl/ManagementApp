using ManagementSystemApp.Models;

namespace ManagementSystemApp.Interfaces;

public interface IWorkerService
{
    IEnumerable<Worker> GetAll();
    Worker? GetById(int id);
    void Create(Worker worker);
    void Edit(Worker worker);
    void Delete(Worker worker);
}