using AutoMapper;
using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.PlanViewModel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;

namespace GymMangment.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            if (!plans.Any()) return [];

            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == planId, ct);
            if (plan == null) return null;

            return _mapper.Map<PlanViewModel>(plan);
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == planId, ct);
            if (plan == null || !plan.IsActive) return null;

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var planRepo = _unitOfWork.GetRepository<Plan>();
            var plan = await planRepo.FirstOrDefaultAsync(p => p.Id == planId, ct);
            if (plan == null) return false;

            var hasActiveMemberships = await _unitOfWork.GetRepository<Membership>()
                .AnyAsync(m => m.planId == planId && m.endDate > DateTime.Now, ct);
            if (hasActiveMemberships) return false;

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.updatedat = DateTime.Now;

            planRepo.update(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> TogglePlanStatusAsync(int planId, CancellationToken ct = default)
        {
            var planRepo = _unitOfWork.GetRepository<Plan>();
            var plan = await planRepo.FirstOrDefaultAsync(p => p.Id == planId, ct);
            if (plan == null) return false;

            if (plan.IsActive)
            {
                var hasActiveMemberships = await _unitOfWork.GetRepository<Membership>()
                    .AnyAsync(m => m.planId == planId && m.endDate > DateTime.Now, ct);
                if (hasActiveMemberships) return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.updatedat = DateTime.Now;

            planRepo.update(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
    }
}
