using GymMangment.BLL.Services.interfaces;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.PL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberServices;

        public MemberController(IMemberServices memberServices)
        {
            this.memberServices = memberServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await memberServices.GetAllMembersAsync(ct);
            return View(members);
        }
        #region create member
        // get baseurl/member/create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion
    }
}
