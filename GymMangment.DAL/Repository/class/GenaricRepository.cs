using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;    
using GymMangment.DAL.Data.Dbcontext;
using System.Linq.Expressions;

namespace GymMangment.DAL.Repository
{
    public class GenaricRepository<Tentity> : IGenaricRepository<Tentity> where Tentity : baseEntity, new()
    {
        private readonly gymdbcontext _dbcontext;
        private readonly DbSet<Tentity> _dbset;
        public GenaricRepository(gymdbcontext dbcontext )
        {
            _dbcontext = dbcontext;
            _dbset = _dbcontext.Set<Tentity>();
        }
        public void Add(Tentity entity)
        {
            _dbset.Add(entity);
        }

        public Task<bool> AnyAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct = default)
        {
            return _dbset.AsNoTracking().AnyAsync(predicate, ct);
        }

        public Task<Tentity?> FirstOrDefaultAsync(Expression<Func<Tentity, bool>> predicate,CancellationToken ct = default)
        {
            return _dbset.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        public void delete(Tentity entity)
        {
            _dbset.Remove(entity);
        }

        public async Task<IEnumerable<Tentity>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        { 
            IQueryable<Tentity> query = tracking ? _dbset : _dbset.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<Tentity?> GetbyidAsync(int id, CancellationToken ct = default)
        {
            return await _dbset.FindAsync(new object?[] { id }, ct);
        }

        public void update(Tentity entity)
        {
            _dbset.Update(entity);
        }

        public Task<Member> GetAllAsync(object id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
