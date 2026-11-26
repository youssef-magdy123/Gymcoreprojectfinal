using GymMangment.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymMangment.DAL.Repository.interfaces
{
    public interface IGenaricRepository<Tentity> where Tentity : baseEntity , new()
    {
        Task <Tentity> GetbyidAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Tentity>> GetAllAsync(bool tracking = false, CancellationToken ct = default); 
        Task<int> Addasync(Tentity entity , CancellationToken ct = default);
        Task<int> updateasync(Tentity entity, CancellationToken ct = default);
        Task<int> deleteasync(Tentity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct = default);
    }
}
