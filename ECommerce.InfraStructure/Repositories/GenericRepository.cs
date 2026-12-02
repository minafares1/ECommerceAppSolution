using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.InfraStructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {


        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
         => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
         => await dbContext.Set<TEntity>().FindAsync(id, ct);

        public void Add(TEntity entity)
         => dbContext.Set<TEntity>().Add(entity);

        public void Remove(TEntity entity)
         => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
         => dbContext.Set<TEntity>().Update(entity);
    }
}
