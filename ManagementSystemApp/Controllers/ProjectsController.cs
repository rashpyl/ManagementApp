using ManagementSystemApp.Builders;
using ManagementSystemApp.Data;
using ManagementSystemApp.Models;
using ManagementSystemApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq;

public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProjectsController(ApplicationDbContext context) => _context = context;

    public IActionResult Index()
    {
        var projects = _context.Projects
            .Include(p => p.Leader)
            .AsNoTracking() // don't track for write. we only read in this endpoint
            .ToList();

        ViewBag.HasWorkers = _context.Workers.Any();
        return View(projects);
    }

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
    public IActionResult Create(ProjectUpsertViewModel vm)
    {
        vm.WorkerOptions = _context.Workers
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToList();

        if (!ModelState.IsValid)
            return View(vm);

        if (vm.LeaderId == null || !_context.Workers.Any(w => w.Id == vm.LeaderId.Value))
        {
            ModelState.AddModelError(nameof(vm.LeaderId), "Selected leader does not exist.");
            return View(vm);
        }

        Project project;
        try
        {
            project = new ProjectBuilder()
                .WithName(vm.Name)
                .WithBudget(vm.Budget, vm.Currency)
                .WithStatus(vm.Status)
                .WithLeader(vm.LeaderId)
                .WithSchedule(vm.StartDate, vm.Deadline)
                .Build();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        _context.Projects.Add(project);
        _context.SaveChanges();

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

        try
        {
            new ProjectBuilder(project)
                .WithName(vm.Name)
                .WithBudget(vm.Budget, vm.Currency)
                .WithStatus(vm.Status)
                .WithLeader(vm.LeaderId)
                .WithSchedule(vm.StartDate, vm.Deadline)
                .Build();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        var selected = (vm.SelectedWorkerIds ?? new()).Distinct().ToHashSet();
        var existing = project.ProjectWorkers.Select(pw => pw.WorkerId).ToHashSet();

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

        try
        {
            new ProjectBuilder(project)
                .WithName(vm.Name)
                .WithBudget(vm.Budget, vm.Currency)
                .WithStatus(vm.Status)
                .WithLeader(vm.LeaderId)
                .WithSchedule(vm.StartDate, vm.Deadline)
                .Build();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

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
