using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_project.Abstractions;
using MVC_project.Models.Session;

namespace MVC_project.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        private async Task PopulateSessionsAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllSessionsWithTrainersAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsByIdAsync(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = $"Session with ID {id} not found.";
                return NotFound();
            }
            return View(session);
        }

        public async Task<IActionResult> Create(int ? TrainerId, CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
            return View(new CreateSessionViewModel() { TrainerId = TrainerId ?? 0, StartDate = DateTime.Now.AddMinutes(1) });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSessionsAsync(ct);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (result == "Session Added Successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if (result == "Failed to create session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result);
            await PopulateSessionsAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionForEditAsync(id, ct);
            if (model is null)
            {
                return NotFound();
            }

            await PopulateSessionsAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSessionsAsync(ct);
                return View(model);
            }

            var result = await _sessionService.EditSessionAsync(model, ct);
            if (result == "Session Updated Successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if (result == "Failed to update session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if (result == "Session is not found")
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, result);
            await PopulateSessionsAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session is null)
            {
                return NotFound();
            }
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int Id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(Id, ct);
            if(result == "Session not found")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if (result == "Session deleted successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if(result == "Failed to delete session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
