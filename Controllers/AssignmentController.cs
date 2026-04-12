using ManagementSystemApp.Data;
using ManagementSystemApp.Interfaces;
using ManagementSystemApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ManagementSystemApp.Controllers
{
    [Route("[controller]")]
    public class AssignmentsController : Controller
    {
        private readonly IAssignmentService _service;

        public AssignmentsController(IAssignmentService service)
        {
            _service = service;
        }

        [HttpGet("Index")]
        public IActionResult Index(int projectId, int workerId)
        {
            if (projectId <= 0 || workerId <= 0)
                return BadRequest("projectId and workerId are required.");

            var pw = _service.GetProjectWorker(projectId, workerId);
            if (pw == null) return NotFound("Project/Worker assignment not found.");

            var items = _service.GetAssignments(pw.Id);

            ViewBag.ProjectWorker = pw;
            return View(items);
        }

        [HttpGet("Create/{projectId:int}/{workerId:int}")]
        public IActionResult CreateByRoute(int projectId, int workerId)
            => Create(projectId, workerId);

        [HttpGet("Create")]
        public IActionResult Create(int projectId, int workerId)
        {
            if (projectId <= 0 || workerId <= 0)
            {
                TempData["Error"] = "Missing projectId/workerId";
                return RedirectToAction("Index", "Projects");
            }

            var pw = _service.GetProjectWorker(projectId, workerId);
            if (pw == null) return NotFound();

            ViewBag.ProjectWorker = pw;
            return View(new Assignment { ProjectWorkerId = pw.Id });
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Assignment assignment)
        {
            if (assignment.ProjectWorkerId <= 0)
                ModelState.AddModelError("", "Missing ProjectWorker");

            var pw = _service.GetProjectWorkerById(assignment.ProjectWorkerId);

            if (pw == null)
                ModelState.AddModelError("", "Assignment not found");

            if (!ModelState.IsValid)
            {
                ViewBag.ProjectWorker = pw;
                return View(assignment);
            }

            _service.CreateAssignment(assignment);

            return RedirectToAction(nameof(Index),
                new { projectId = pw!.ProjectId, workerId = pw.WorkerId });
        }

        [HttpGet("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var assignment = _service.GetAssignmentWithRelations(id);
            if (assignment == null) return NotFound();

            return View(assignment);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Assignment updated)
        {
            if (id != updated.Id) return BadRequest();

            if (!ModelState.IsValid) return View(updated);

            _service.UpdateAssignment(updated);

            var pw = _service.GetProjectWorkerById(updated.ProjectWorkerId)!;

            return RedirectToAction(nameof(Index),
                new { projectId = pw.ProjectId, workerId = pw.WorkerId });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var assignment = _service.GetAssignmentWithRelations(id);
            if (assignment == null) return NotFound();

            var projectId = assignment.ProjectWorker.ProjectId;
            var workerId = assignment.ProjectWorker.WorkerId;

            _service.DeleteAssignment(id);

            return RedirectToAction(nameof(Index), new { projectId, workerId });
        }
    }
}