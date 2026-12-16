using GymMangment.BLL.Common;
using GymMangment.BLL.viewmodels.memberviewmodel;

namespace GymMangment.BLL.Services.interfaces
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Result> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);
        Task<MemberViewModels?> GetMemberByIdAsync(int memberId, CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
        Task<HealthRecordViewModel?> GetMemberRecordHealthAsync(int memberId, CancellationToken ct = default);
        Task<MemberToUpdateViewModel?> GetMembertoupdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailsAsync(int memberId, MemberToUpdateViewModel member, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default);
    }
}
