using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.memberviewmodel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberServices;
        private readonly IAttatchmentService _attatchmentService;

        public MemberController(IMemberServices memberServices, IAttatchmentService attatchmentService)
        {
            _memberServices = memberServices;
            _attatchmentService = attatchmentService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberServices.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> createmember(CreateMemberViewModel member, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", member);
            }

            var result = await _memberServices.CreateMemberAsync(member, ct);
            if (!result.success)
            {
                var errorMessage = result.error ?? "Failed to create member.";
                TempData["error message"] = errorMessage;
                ModelState.AddModelError(string.Empty, errorMessage);
                return View("Create", member);
            }

            TempData["success message"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Picture(string? fileName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return NotFound();

            var fileResult = await _attatchmentService.GetFileAsync(fileName, "MemberPhotos", ct);
            if (fileResult == null)
                return NotFound();

            return File(fileResult.Value.FileBytes, fileResult.Value.ContentType);
        }

        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberServices.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["error message"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var result = await _memberServices.GetMemberRecordHealthAsync(id, ct);
            if (result == null)
            {
                TempData["error message"] = "Health record not found for the specified member.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var member = await _memberServices.GetMembertoupdateAsync(id, ct);
            if (member == null)
            {
                TempData["error message"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel member, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View("EditMember", member);
            }

            var result = await _memberServices.UpdateMemberDetailsAsync(id, member, ct);
            if (!result)
            {
                TempData["error message"] = "Failed to update member.";
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View("EditMember", member);
            }

            TempData["success message"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberServices.GetMemberByIdAsync(id, ct);
            if (member == null)
            {
                TempData["error message"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberServices.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["error message"] = "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }

            TempData["success message"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
