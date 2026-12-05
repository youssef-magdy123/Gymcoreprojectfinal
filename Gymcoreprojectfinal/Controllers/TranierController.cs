using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.TranerViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.PL.Controllers
{
    [Authorize]
    public class TranierController : Controller
    {
        private readonly ITrainServices _trainServices;

        public TranierController(ITrainServices trainServices)
        {
            _trainServices = trainServices;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainServices.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainServices.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["error message"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTranierViewModel trainer, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(trainer);
            }

            var result = await _trainServices.CreateTrainerAsync(trainer, ct);
            if (!result)
            {
                TempData["error message"] = "Email or phone already exists.";
                ModelState.AddModelError(string.Empty, "Email or phone already exists.");
                return View(trainer);
            }

            TempData["success message"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainServices.GetTrainerToUpdateAsync(id, ct);
            if (trainer == null)
            {
                TempData["error message"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel trainer, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(trainer);
            }

            var result = await _trainServices.UpdateTrainerDetailsAsync(id, trainer, ct);
            if (!result)
            {
                TempData["error message"] = "Failed to update trainer.";
                ModelState.AddModelError(string.Empty, "Failed to update trainer.");
                return View(trainer);
            }

            TempData["success message"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainServices.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["error message"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _trainServices.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["error message"] = "Failed to delete trainer.";
                return RedirectToAction(nameof(Index));
            }

            TempData["success message"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
