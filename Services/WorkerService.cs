using ManagementSystemApp.Data;
using ManagementSystemApp.Interfaces;
using ManagementSystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ManagementSystemApp.Services;

public class WorkerService : IWorkerService
{
    private readonly ApplicationDbContext _context;

    public WorkerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Worker> GetAll()
    {
        return _context.Workers.ToList();
    }

    public Worker? GetById(int id)
    {
        return _context.Workers
            .Include(w => w.Supervisor)
            .FirstOrDefault(w => w.Id == id);
    }

    public void Create(Worker worker)
    {
        _context.Workers.Add(worker);
        _context.SaveChanges();
    }
    
    public Worker? Details(int id)
    {
        return _context.Workers.Find(id);
    }
    
    public void Edit(Worker worker)
    {
        _context.Workers.Update(worker);
        _context.SaveChanges();
    }
    
    public void Delete(Worker worker)
    {
        _context.Workers.Remove(worker);
        _context.SaveChanges();
    }
}