using ManagementSystemApp.Data;
using ManagementSystemApp.Models;
using ManagementSystemApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProjectsController(ApplicationDbContext context) => _context = context;

    public IActionResult Index()
    {
        var projects = _context.Projects
            .Include(p => p.Leader)
            .AsNoTracking()
            .ToList();

        ViewBag.HasWorkers = _context.Workers.Any();
        return View(projects);
    }

    // ---------- CREATE ----------
    [HttpGet]
    public IActionResult Create()
    {
        if (!_context.Workers.Any())
        {
            TempData["Error"] = "Please add at least one worker before creating a project.";
            return RedirectToAction("Create", "Workers");
        }

        var vm = new ProjectUpsertViewModel
        {
            WorkerOptions = _context.Workers
                .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
                .ToList(),
            Status = "Planned",
            Currency = "CZK"
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProjectUpsertViewModel vm)
    {
        vm.WorkerOptions = _context.Workers
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToList();

        if (!ModelState.IsValid)
            return View(vm);

        // Ensure the selected leader exists
        if (vm.LeaderId == null || !_context.Workers.Any(w => w.Id == vm.LeaderId.Value))
        {
            ModelState.AddModelError(nameof(vm.LeaderId), "Selected leader does not exist.");
            return View(vm);
        }

        var project = new Project
        {
            Name = vm.Name,
            Budget = vm.Budget,
            Currency = vm.Currency,
            Status = vm.Status,
            LeaderId = vm.LeaderId,
            StartDate = vm.StartDate,
            Deadline = vm.Deadline
        };

        _context.Projects.Add(project);
        _context.SaveChanges();

        // Add selected workers to join table (optional list; can include or exclude leader)
        var workerIds = (vm.SelectedWorkerIds ?? new()).Distinct().ToList();

        foreach (var wid in workerIds)
        {
            _context.ProjectWorkers.Add(new ProjectWorker
            {
                ProjectId = project.Id,
                WorkerId = wid,
                Task = "Unassigned"
            });
        }

        _context.SaveChanges();
        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    // ---------- EDIT ----------
    [HttpGet]
    public IActionResult Edit(int id, int? newWorkerId)
    {
        var project = _context.Projects
            .Include(p => p.ProjectWorkers)
            .FirstOrDefault(p => p.Id == id);

        if (project == null) return NotFound();

        var selectedIds = project.ProjectWorkers.Select(pw => pw.WorkerId).ToList();
        if (newWorkerId.HasValue && !selectedIds.Contains(newWorkerId.Value))
            selectedIds.Add(newWorkerId.Value);

        var vm = new ProjectUpsertViewModel
        {
            Id = project.Id,
            Name = project.Name,
            Budget = project.Budget,
            Currency = project.Currency,
            Status = project.Status,
            LeaderId = project.LeaderId,
            StartDate = project.StartDate,
            Deadline = project.Deadline,
            SelectedWorkerIds = selectedIds,
            WorkerOptions = _context.Workers
                .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProjectUpsertViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        vm.WorkerOptions = _context.Workers
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToList();

        if (!ModelState.IsValid)
            return View(vm);

        var project = _context.Projects
            .Include(p => p.ProjectWorkers)
            .FirstOrDefault(p => p.Id == id);

        if (project == null) return NotFound();

        // Update scalar fields
        project.Name = vm.Name;
        project.Budget = vm.Budget;
        project.Currency = vm.Currency;
        project.Status = vm.Status;
        project.LeaderId = vm.LeaderId;
        project.StartDate = vm.StartDate;
        project.Deadline = vm.Deadline;

        // Sync project workers (many-to-many)
        var selected = (vm.SelectedWorkerIds ?? new()).Distinct().ToHashSet();
        var existing = project.ProjectWorkers.Select(pw => pw.WorkerId).ToHashSet();

        // Add new
        var toAdd = selected.Except(existing).ToList();
        foreach (var wid in toAdd)
        {
            _context.ProjectWorkers.Add(new ProjectWorker
            {
                ProjectId = project.Id,
                WorkerId = wid,
                Task = "Unassigned"
            });
        }

        // Remove unselected
        var toRemove = existing.Except(selected).ToList();
        if (toRemove.Any())
        {
            var removeRows = project.ProjectWorkers.Where(pw => toRemove.Contains(pw.WorkerId)).ToList();
            _context.ProjectWorkers.RemoveRange(removeRows);
        }

        _context.SaveChanges();
        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveAndAddWorker(int id, ProjectUpsertViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        var project = _context.Projects
            .Include(p => p.ProjectWorkers)
            .FirstOrDefault(p => p.Id == id);

        if (project == null) return NotFound();

        project.Name = vm.Name;
        project.Budget = vm.Budget;
        project.Currency = vm.Currency;
        project.Status = vm.Status;
        project.LeaderId = vm.LeaderId;
        project.StartDate = vm.StartDate;
        project.Deadline = vm.Deadline;

        var selected = (vm.SelectedWorkerIds ?? new()).Distinct().ToHashSet();
        var existing = project.ProjectWorkers.Select(pw => pw.WorkerId).ToHashSet();

        foreach (var wid in selected.Except(existing))
        {
            _context.ProjectWorkers.Add(new ProjectWorker
            {
                ProjectId = project.Id,
                WorkerId = wid,
                Task = "Unassigned"
            });
        }

        var toRemove = existing.Except(selected).ToList();
        if (toRemove.Any())
        {
            var removeRows = project.ProjectWorkers.Where(pw => toRemove.Contains(pw.WorkerId)).ToList();
            _context.ProjectWorkers.RemoveRange(removeRows);
        }

        _context.SaveChanges();
        return RedirectToAction("Create", "Workers", new { returnToProjectId = id });
    }

    // ---------- DETAILS ----------
    public IActionResult Details(int id)
    {
        var project = _context.Projects
            .Include(p => p.Leader)
            .Include(p => p.ProjectWorkers).ThenInclude(pw => pw.Worker)
            .FirstOrDefault(p => p.Id == id);

        if (project == null) return NotFound();
        return View(project);
    }
}
