using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Sessions;

namespace MVCDemo03.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainersAsync(ct);
            var start = DateTime.Now.Date.AddDays(1).AddHours(18);
            return View(new CreateSessionViewModel { StartDate = start, EndDate = start.AddHours(1), Capacity = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result)
            {
                await LoadTrainersAsync(ct);
                ModelState.AddModelError("", "Session could not be created. Check the dates and make sure the trainer is free at that time.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Session created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found or it has already started, so it can't be edited";
                return RedirectToAction(nameof(Index));
            }
            await LoadTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result)
            {
                await LoadTrainersAsync(ct);
                ModelState.AddModelError("", "No edits were saved. Only upcoming sessions can be edited, and the trainer must be free at that time.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Session updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.RemoveSessionAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Session deleted successfully";
            else
                TempData["ErrorMessage"] = "Session could not be deleted. Ongoing sessions can't be removed.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTrainersAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
