using AutoMapper;
using GymMangment.BLL.viewmodels.memberviewmodel;
using GymMangment.BLL.viewmodels.PlanViewModel;
using GymMangment.BLL.viewmodels.SessionViewModel;
using GymMangment.DAL.Data.Models;
using System.Globalization;
using static GymMangment.DAL.Data.Models.GymUser;

namespace GymMangment.BLL.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapSession();
            MapPlan();
        }

        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Birthofdate, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.phone, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new userAddress
                {
                    BuildingNumber = src.BuildingNumber.ToString(CultureInfo.InvariantCulture),
                    City = src.City,
                    Street = src.Street
                }))
                .ForMember(dest => dest.healthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));

            CreateMap<HealthRecordViewModel, HealthRecord>()
                .ForMember(dest => dest.notes, opt => opt.MapFrom(src => src.Note ?? string.Empty))
                .ReverseMap()
                .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.notes));

            CreateMap<Member, MemberViewModels>()
                .ForMember(dest => dest.Phonenumber, opt => opt.MapFrom(src => src.phone))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.City}, {src.Address.Street}, {src.Address.BuildingNumber}"));

            CreateMap<Member, CreateMemberViewModel>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Birthofdate))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.phone))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => int.Parse(src.Address.BuildingNumber, CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.phone))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address != null ? src.Address.BuildingNumber : string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : string.Empty))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address != null ? src.Address.Street : string.Empty));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.photo, opt => opt.Ignore())
                .ForMember(dest => dest.phone, opt => opt.MapFrom(src => src.Phone))
                .AfterMap((src, dest) =>
                {
                    dest.Address ??= new userAddress();
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.updatedat = DateTime.Now;
                });
        }

        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.capacity, opt => opt.MapFrom(src => src.Capacity))
                .ForMember(dest => dest.startTime, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.endTime, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.trainerId, opt => opt.MapFrom(src => src.TrainerId))
                .ForMember(dest => dest.categoryId, opt => opt.MapFrom(src => src.CategoryId));
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
        }
    }
}
