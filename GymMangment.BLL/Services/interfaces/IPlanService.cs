using GymMangment.BLL.viewmodels.PlanViewModel;

namespace GymMangment.BLL.Services.interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(int planId, CancellationToken ct = default);
    }
}
