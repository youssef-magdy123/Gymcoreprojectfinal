using GymMangment.BLL.viewmodels.TranerViewModel;

namespace GymMangment.BLL.Services.interfaces
{
    public interface ITrainServices
    {
        Task<IEnumerable<TrainerviewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTranierViewModel trainer, CancellationToken ct = default);
        Task<TrainerviewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default);
        Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel trainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}
