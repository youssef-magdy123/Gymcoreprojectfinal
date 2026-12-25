using GymMangment.BLL.Common;
using GymMangment.BLL.viewmodels.SessionViewModel;

namespace GymMangment.BLL.Services.interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel session, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int sessionId, UpdateSessionViewModel session, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<SessionSelectItemViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<SessionSelectItemViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<Result> CreateSessionsAsync(CreateSessionViewModel model, CancellationToken ct = default);
    }
}
