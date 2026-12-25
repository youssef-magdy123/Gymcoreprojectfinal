using GymMangment.BLL.viewmodels.AnalyticsViewModel;

namespace GymMangment.BLL.Services.interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
