using AutoMapper;
using GymMangment.BLL.Common;
using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.memberviewmodel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;

namespace GymMangment.BLL.Services.Classes
{
    public class MemberService : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttatchmentService _attatchmentService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttatchmentService attatchmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attatchmentService = attatchmentService;
        }

        public async Task<Result> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var exists = await memberRepo.AnyAsync(m => m.Email == member.Email || m.phone == member.Phone, ct);
            if (exists)
                return Result.Fail("Email or phone already exists.");

            if (member.PhotoFile == null || member.PhotoFile.Length == 0)
                return Result.ValidationError("Profile photo is required.");

            await using var stream = member.PhotoFile.OpenReadStream();
            var uploadResult = await _attatchmentService.UploadAsync(
                stream,
                member.PhotoFile.FileName,
                "MemberPhotos",
                ct);

            if (!uploadResult.success || string.IsNullOrEmpty(uploadResult.value))
                return Result.ValidationError(uploadResult.error ?? "Failed to upload profile photo.");

            var memberEntity = _mapper.Map<Member>(member);
            memberEntity.photo = uploadResult.value;

            memberRepo.Add(memberEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result <= 0)
            {
                _attatchmentService.delete(uploadResult.value, "MemberPhotos");
                return Result.Fail("Failed to create member.");
            }

            return Result.Ok();
        }

        public async Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) return [];

            return _mapper.Map<IEnumerable<MemberViewModels>>(members);
        }

        public async Task<HealthRecordViewModel?> GetMemberRecordHealthAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.memberId == memberId, ct);
            if (record == null) return null;

            return _mapper.Map<HealthRecordViewModel>(record);
        }

        public async Task<MemberToUpdateViewModel?> GetMembertoupdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().FirstOrDefaultAsync(m => m.Id == memberId, ct);
            if (member == null) return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberDetailsAsync(int memberId, MemberToUpdateViewModel member, CancellationToken ct = default)
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var memberEntity = await memberRepo.FirstOrDefaultAsync(m => m.Id == memberId, ct);
            if (memberEntity == null) return false;

            var duplicateExists = await memberRepo.AnyAsync(
                m => (m.Email == member.Email || m.phone == member.Phone) && m.Id != memberId, ct);
            if (duplicateExists) return false;

            _mapper.Map(member, memberEntity);

            memberRepo.update(memberEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<MemberViewModels?> GetMemberByIdAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().FirstOrDefaultAsync(m => m.Id == memberId, ct);
            if (member == null) return null;

            return _mapper.Map<MemberViewModels>(member);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().FirstOrDefaultAsync(m => m.Id == memberId, ct);
            if (member == null) return null;

            var memberships = await _unitOfWork.GetRepository<Membership>().GetAllAsync(ct: ct);
            var activeMembership = memberships
                .Where(m => m.memberId == memberId && m.endDate > DateTime.Now)
                .OrderByDescending(m => m.endDate)
                .FirstOrDefault();

            string? planName = null;
            if (activeMembership != null)
            {
                var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == activeMembership.planId, ct);
                planName = plan?.Name;
            }

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Photo = member.photo,
                PlanName = planName,
                Email = member.Email,
                Phone = member.phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.Birthofdate.ToShortDateString(),
                MembershipStartDate = activeMembership != null ? activeMembership.createdat.ToShortDateString() : "N/A",
                MembershipEndDate = activeMembership != null ? activeMembership.endDate.ToShortDateString() : "N/A",
                Address = $"{member.Address.City}, {member.Address.Street}, {member.Address.BuildingNumber}"
            };
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var member = await memberRepo.GetbyidAsync(memberId, ct);
            if (member == null) return false;

            var hasBooking = await _unitOfWork.GetRepository<Booking>().AnyAsync(
                b => b.memberId == memberId && b.session.startTime > DateTime.Now, ct);
            if (hasBooking) return false;

            memberRepo.delete(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0 && !string.IsNullOrEmpty(member.photo))
            {
                _attatchmentService.delete(member.photo, "MemberPhotos");
            }
            return result > 0;
        }
    }
}
