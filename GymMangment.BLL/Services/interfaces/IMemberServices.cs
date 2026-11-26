using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using GymMangment.BLL.viewmodels.memberviewmodel;
using GymMangment.DAL.Data.Models;

namespace GymMangment.BLL.Services.interfaces
{
     public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct = default);
        Task<bool> creatememberasync(CreateMemberViewModel member, CancellationToken ct = default);
    }
}
