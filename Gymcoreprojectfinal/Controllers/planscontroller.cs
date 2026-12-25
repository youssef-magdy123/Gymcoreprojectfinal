using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.PlanViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan cannot be edited or was not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update plan (it may have active memberships).";
                ModelState.AddModelError(string.Empty, "Failed to update plan.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var result = await _planService.TogglePlanStatusAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update plan status (it may have active memberships).";
            }
            else
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
