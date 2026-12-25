using GymMangment.DAL.Repository.interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Data.Dbcontext;

namespace GymMangment.DAL.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public readonly gymdbcontext dbcontext;
        private readonly Dictionary<string, object> _repositories = new Dictionary<string, object>();
        public UnitOfWork(gymdbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public IGenaricRepository<TEntity> GetRepository<TEntity>() where TEntity : baseEntity, new()
        {
            var typeName = typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName , out object? value))
            {
                return ((IGenaricRepository < TEntity >) value);
            }
            else
            {
                var repository = new GenaricRepository<TEntity>(dbcontext);
                _repositories.Add(typeName, repository);
                return repository;
            }
        }
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return dbcontext.SaveChangesAsync(ct);
        }
    }
}
