using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.SessionViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangment.PL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadDropDownsAsync(ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel session, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(ct);
                return View(session);
            }

            var result = await _sessionService.CreateSessionAsync(session, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to create session. Check dates, trainer, and category.";
                ModelState.AddModelError(string.Empty, "Failed to create session. Ensure End Time is after Start Time and Start Time is not in the past.");
                await LoadDropDownsAsync(ct);
                return View(session);
            }

            TempData["SuccessMessage"] = "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            await LoadTrainersDropDownAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel session, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersDropDownAsync(ct);
                return View(session);
            }

            var result = await _sessionService.UpdateSessionAsync(id, session, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update session.";
                ModelState.AddModelError(string.Empty, "Failed to update session. Ensure the session hasn't started and End Time is after Start Time.");
                await LoadTrainersDropDownAsync(ct);
                return View(session);
            }

            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete session.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> CreateSession(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(ct);
                return View(model);
            }
            var result = await _sessionService.CreateSessionsAsync(model, ct);
            if (result.success)
            {
                TempData["ErrorMessage"] = result.error ?? "Failed to create session.";
                ModelState.AddModelError(string.Empty, result.error ?? "Failed to create session.");
                await LoadDropDownsAsync(ct);
                return View(model);
            }
            TempData["SuccessMessage"] = "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropDownsAsync(CancellationToken ct)
        {
            var categories = await _sessionService.GetCategoriesForDropDownAsync(ct);
            ViewBag.Categories = new SelectList(categories, nameof(SessionSelectItemViewModel.Id), nameof(SessionSelectItemViewModel.Name));
            await LoadTrainersDropDownAsync(ct);
        }

        private async Task LoadTrainersDropDownAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, nameof(SessionSelectItemViewModel.Id), nameof(SessionSelectItemViewModel.Name));
        }
    }
}
