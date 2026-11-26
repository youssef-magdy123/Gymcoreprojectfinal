using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.memberviewmodel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;



namespace GymMangment.BLL.Services.Classes
{
    public class MemberService : IMemberServices
    {
        private readonly IGenaricRepository<Member> _memberRepository;

        public MemberService(IGenaricRepository<Member> memberRepository)
        {
            this._memberRepository = memberRepository;
        }

        public async Task<bool> creatememberasync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            //var members = await _memberRepository.GetAllAsync(ct: ct);
            //var email = members.Any(m => m.Email == member.Email);
            var emailexist = await _memberRepository.AnyAsync(m => m.Email == member.Email, ct);
            var phoneexist = await _memberRepository.AnyAsync(m => m.phone == member.Phone, ct);
            if (emailexist || phoneexist) return false;
            var memberentity = new Member()
            {
                Name = member.Name


            };

        }

        public async Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct: ct);
            if (members.Any()) return [];
            //List<MemberViewModels> memberViewModels= new List<MemberViewModels>();
            //foreach (var item in members)
            //{
            //    var memberviewmodel =new MemberViewModels
            //    {
            //        Id = item.Id,
            //        photo = item.photo,
            //        Name = item.Name,
            //        Email = item.Email,
            //        Phonenumber = item.phone,
            //        Address = $"{item.Address.City}, {item.Address.Street}, {item.Address.BuildingNumber}",
            //        Gender = item.Gender.ToString()
            //    };
            //    memberViewModels.Add(memberviewmodel);
            //}
            //return memberViewModels;


            var memberViewModels = members.Select(item => new MemberViewModels
            {
                Id = item.Id,
                photo = item.photo,
                Name = item.Name,
                Email = item.Email,
                Phonenumber = item.phone,
                Address = $"{item.Address.City}, {item.Address.Street}, {item.Address.BuildingNumber}",
                Gender = item.Gender.ToString()
            }).ToList();
            return memberViewModels;
        }
    }
}
