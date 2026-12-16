using GymMangment.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Repository.interfaces
{
    public interface IUnitOfWork
    {
        IGenaricRepository<TEntity> GetRepository<TEntity>() where TEntity : baseEntity, new();
        Task<int> SaveChangesAsync(CancellationToken ct = default);

    }
}
