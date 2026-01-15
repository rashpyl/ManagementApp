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
    public IActionResult Create()
    {
        return View(new Worker());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Worker worker)
    {
        if (!ModelState.IsValid) return View(worker);

        _workerService.Create(worker);
        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult Details(int id)
    {
        var worker = _workerService.GetById(id);
        if (worker == null) return NotFound();

        return View(worker);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var worker = _workerService.GetById(id);

        ViewBag.Workers = _workerService.GetAll()
            .Select(w => new { w.Id, w.Name })
            .ToList();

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
