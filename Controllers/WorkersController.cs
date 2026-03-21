using ManagementSystemApp.Data;
using ManagementSystemApp.Models; // ← add this for Worker
using Microsoft.AspNetCore.Mvc;

namespace ManagementSystemApp.Controllers;

public class WorkersController : Controller
{
    private readonly ApplicationDbContext context;

    public WorkersController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public IActionResult Index()
    {
        var workers = context.Workers.ToList();
        return View(workers);
    }

    [HttpGet]
    public IActionResult GetAllWorkers()
    {
        var allWorkers = context.Workers.ToList();
        return Ok(allWorkers);
    }

    // ✅ Create GET
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Worker());
    }

    // ✅ Create POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Worker worker)
    {
        if (!ModelState.IsValid) return View(worker);

        context.Workers.Add(worker);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // (stubs kept as-is; implement later if needed)
    [HttpGet]
    public IActionResult Edit(int id) => View();
    [HttpPost]
    public IActionResult Delete(int id) => View();
}