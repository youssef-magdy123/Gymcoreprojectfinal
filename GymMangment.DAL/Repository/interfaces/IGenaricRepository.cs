using GymMangment.DAL.Data.Models;
using System.Linq.Expressions;

namespace GymMangment.DAL.Repository.interfaces
{
    public interface IGenaricRepository<Tentity> where Tentity : baseEntity, new()
    {
        Task<Tentity?> GetbyidAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Tentity>> GetAllAsync(bool tracking = false, CancellationToken ct = default);
        void Add(Tentity entity);
        void update(Tentity entity);
        void delete(Tentity entity);
        Task<bool> AnyAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct = default);
        Task<Tentity?> FirstOrDefaultAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct = default);
    }
}
