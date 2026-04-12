using ManagementSystemApp.Data;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManagementSystemApp.Controllers;

public class ProjectWorkersController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectWorkersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Details(int id)
    {
        var pw = _context.ProjectWorkers
            .Include(x => x.Worker)
            .Include(x => x.Project)
            .FirstOrDefault(x => x.Id == id);

        if (pw == null) return NotFound();
        return View(pw);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var pw = _context.ProjectWorkers
            .Include(x => x.Worker)
            .Include(x => x.Project)
            .FirstOrDefault(x => x.Id == id);

        if (pw == null) return NotFound();
        return View(pw);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProjectWorker pw)
    {
        var existing = _context.ProjectWorkers
            .Include(x => x.Project)
            .FirstOrDefault(x => x.Id == id);
        if (existing == null) return NotFound();

        existing.Task = pw.Task;
        existing.Description = pw.Description;
        existing.Progress = pw.Progress;
        existing.StartDate = pw.StartDate;
        existing.Deadline = pw.Deadline;
        existing.OneTimePayout = pw.OneTimePayout;
        existing.OneTimePayoutCurrency = pw.OneTimePayoutCurrency;
        existing.IsOneTimePayout = pw.OneTimePayout.HasValue && pw.OneTimePayout.Value > 0;

        if (pw.Deadline.HasValue && existing.Project?.Deadline.HasValue == true
            && pw.Deadline.Value > existing.Project.Deadline.Value)
        {
            TempData["Warning"] = $"Warning: worker deadline ({pw.Deadline.Value:dd.MM.yyyy}) exceeds the project deadline ({existing.Project.Deadline.Value:dd.MM.yyyy}).";
        }

        _context.SaveChanges();
        return RedirectToAction(nameof(Details), new { id });
    }
}
