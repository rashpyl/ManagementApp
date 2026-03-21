using ManagementSystemApp.Data;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManagementSystemApp.Controllers
{
    [Route("[controller]")] // /Assignments
    public class AssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AssignmentsController(ApplicationDbContext context) => _context = context;

        // /Assignments/Index?projectId=1&workerId=2
        [HttpGet("Index")]
        public IActionResult Index(int projectId, int workerId)
        {
            if (projectId <= 0 || workerId <= 0)
                return BadRequest("projectId and workerId are required.");

            var pw = _context.ProjectWorkers
                .Include(x => x.Project)
                .Include(x => x.Worker)
                .FirstOrDefault(x => x.ProjectId == projectId && x.WorkerId == workerId);

            if (pw == null) return NotFound("Project/Worker assignment not found.");

            var items = _context.Assignments
                .Where(a => a.ProjectWorkerId == pw.Id)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            ViewBag.ProjectWorker = pw;
            return View(items);
        }

        // Prefer clean route: /Assignments/Create/1/2
        [HttpGet("Create/{projectId:int}/{workerId:int}")]
        public IActionResult CreateByRoute(int projectId, int workerId)
            => Create(projectId, workerId); // reuse logic

        // Also support querystring: /Assignments/Create?projectId=1&workerId=2
        [HttpGet("Create")]
        public IActionResult Create(int projectId, int workerId)
        {
            if (projectId <= 0 || workerId <= 0)
            {
                TempData["Error"] = "Open this page from a project worker link. (Missing projectId/workerId)";
                return RedirectToAction("Index", "Projects");
            }

            var pw = _context.ProjectWorkers
                .Include(x => x.Project).Include(x => x.Worker)
                .FirstOrDefault(x => x.ProjectId == projectId && x.WorkerId == workerId);

            if (pw == null) return NotFound("Project/Worker assignment not found.");

            ViewBag.ProjectWorker = pw;
            return View(new Assignment { ProjectWorkerId = pw.Id });
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Assignment assignment)
        {
            if (assignment.ProjectWorkerId <= 0)
                ModelState.AddModelError("", "Internal error: Project/Worker link is missing.");

            var pw = _context.ProjectWorkers
                .Include(x => x.Project).Include(x => x.Worker)
                .FirstOrDefault(x => x.Id == assignment.ProjectWorkerId);

            if (pw == null)
                ModelState.AddModelError("", "Assignment (project/worker) not found.");

            if (!ModelState.IsValid)
            {
                ViewBag.ProjectWorker = pw; // make page render again with errors
                return View(assignment);
            }

            _context.Assignments.Add(assignment);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index), new { projectId = pw.ProjectId, workerId = pw.WorkerId });
        }

        [HttpGet("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var assignment = _context.Assignments
                .Include(a => a.ProjectWorker).ThenInclude(pw => pw.Project)
                .Include(a => a.ProjectWorker).ThenInclude(pw => pw.Worker)
                .FirstOrDefault(a => a.Id == id);
            if (assignment == null) return NotFound();

            return View(assignment);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Assignment updated)
        {
            if (id != updated.Id) return BadRequest();

            var assignment = _context.Assignments
                .Include(a => a.ProjectWorker)
                .FirstOrDefault(a => a.Id == id);
            if (assignment == null) return NotFound();

            if (!ModelState.IsValid) return View(updated);

            assignment.Title = updated.Title;
            assignment.Description = updated.Description;
            assignment.DueAt = updated.DueAt;
            assignment.Status = updated.Status;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index),
                new { projectId = assignment.ProjectWorker.ProjectId, workerId = assignment.ProjectWorker.WorkerId });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var assignment = _context.Assignments
                .Include(a => a.ProjectWorker)
                .FirstOrDefault(a => a.Id == id);
            if (assignment == null) return NotFound();

            var projectId = assignment.ProjectWorker.ProjectId;
            var workerId = assignment.ProjectWorker.WorkerId;

            _context.Assignments.Remove(assignment);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index), new { projectId, workerId });
        }
    }
}
