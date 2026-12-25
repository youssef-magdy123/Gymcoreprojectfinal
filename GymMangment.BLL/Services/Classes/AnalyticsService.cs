using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.AnalyticsViewModel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;

namespace GymMangment.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            var memberships = await _unitOfWork.GetRepository<Membership>().GetAllAsync(ct: ct);
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            var sessions = await _unitOfWork.GetRepository<Session>().GetAllAsync(ct: ct);

            var now = DateTime.Now;
            var activeMemberIds = memberships
                .Where(m => m.endDate > now)
                .Select(m => m.memberId)
                .Distinct()
                .Count();

            return new AnalyticsViewModel
            {
                TotalMembers = members.Count(),
                ActiveMembers = activeMemberIds,
                Trainers = trainers.Count(),
                UpcomingSessions = sessions.Count(s => s.startTime > now),
                OngoingSessions = sessions.Count(s => s.startTime <= now && s.endTime >= now),
                CompletedSessions = sessions.Count(s => s.endTime < now)
            };
        }
    }
}
