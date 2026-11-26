using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymMangment.DAL.Data.Dbcontext;
using GymMangment.DAL.Repository.interfaces;
using GymMangment.DAL.Data.Models;

namespace GymMangment.DAL.Data.Controllers
{
    public class PlansController : Controller
    {

        private readonly IGenaricRepository<Plan> PlanRepository;

        public IGenaricRepository<Plan> PlanRepository1 => PlanRepository;

        public PlansController(IGenaricRepository<Plan> repository)//create new planrespsitory
        {
            PlanRepository = repository;
        }

       //  private readonly gymdbcontext dbcontext;

        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var plans = await PlanRepository1.GetAllAsync(ct: ct);

            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await PlanRepository1.GetbyidAsync(id, ct);

            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }
    }
}