using ManagementSystemApp.Interfaces;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManagementSystemApp.Controllers;

public class WorkersController : Controller
{
    private readonly IWorkerService _workerService;

    public WorkersController(IWorkerService workerService)
    {
        _workerService = workerService;
    }

    public IActionResult Index(
        string? name,
        string? position,
        string? city,
        decimal? salaryMin,
        decimal? salaryMax,
        Currency? currency)
    {
        var workers = _workerService.GetAll().AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            workers = workers.Where(w => w.Name.ToLower().Contains(name.ToLower()));

        if (!string.IsNullOrWhiteSpace(position))
            workers = workers.Where(w => w.Position.ToLower().Contains(position.ToLower()));

        if (!string.IsNullOrWhiteSpace(city))
            workers = workers.Where(w => w.City != null && w.City.ToLower().StartsWith(city.ToLower()));

        if (salaryMin.HasValue)
            workers = workers.Where(w => w.Salary >= salaryMin.Value);

        if (salaryMax.HasValue)
            workers = workers.Where(w => w.Salary <= salaryMax.Value);

        if (currency.HasValue)
            workers = workers.Where(w => w.Currency == currency.Value);

        return View(workers.ToList());
    }

    [HttpGet]
    public IActionResult GetAllWorkers()
    {
        var allWorkers = _workerService.GetAll();
        return Ok(allWorkers);
    }

    [HttpGet]
    public IActionResult Create(int? returnToId)
    {
        ViewBag.Workers = _workerService.GetAll()
            .Select(w => new { w.Id, w.Name })
            .ToList();
        ViewBag.ReturnToId = returnToId;
        return View(new Worker());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Worker worker, int? returnToId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Workers = _workerService.GetAll()
                .Select(w => new { w.Id, w.Name })
                .ToList();
            ViewBag.ReturnToId = returnToId;
            return View(worker);
        }

        _workerService.Create(worker);

        if (returnToId.HasValue)
        {
            var origin = _workerService.GetById(returnToId.Value);
            if (origin != null)
            {
                origin.SupervisorId = worker.Id;
                _workerService.Edit(origin);
                return RedirectToAction(nameof(Details), new { id = returnToId.Value, newSupervisorId = worker.Id });
            }
        }

        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult Details(int id, int? newSupervisorId)
    {
        var worker = _workerService.GetById(id);
        if (worker == null) return NotFound();

        if (newSupervisorId.HasValue)
        {
            var newSupervisor = _workerService.GetById(newSupervisorId.Value);
            if (newSupervisor != null)
            {
                ViewBag.NewSupervisorId = newSupervisor.Id;
                ViewBag.NewSupervisorName = newSupervisor.Name;
            }
        }

        return View(worker);
    }

    [HttpGet]
    public IActionResult Edit(int id, int? newSupervisorId)
    {
        var worker = _workerService.GetById(id);
        if (worker == null) return NotFound();

        ViewBag.Workers = _workerService.GetAll()
            .Select(w => new { w.Id, w.Name })
            .ToList();

        if (newSupervisorId.HasValue)
            worker.SupervisorId = newSupervisorId.Value;

        return View(worker);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Worker worker, int[] selectedDays)
    {

        worker.WorkingDays = selectedDays
            .Aggregate((WorkDays)0, (current, day) => current | (WorkDays)day);


        if (!ModelState.IsValid)
        {
            ViewBag.Workers = _workerService.GetAll()
                .Select(w => new { w.Id, w.Name })
                .ToList();
            
            return View(worker);
        }
           

        _workerService.Edit(worker);

        return RedirectToAction("Details", new { id = worker.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var worker = _workerService.GetById(id);
        if (worker != null)
        {
            _workerService.Delete(worker);
        }
        return RedirectToAction(nameof(Index));
    }
}
