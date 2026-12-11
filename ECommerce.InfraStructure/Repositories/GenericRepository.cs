using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;
using ECommerce.InfraStructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.InfraStructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Get 
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs);
            return await query.AsNoTracking().ToListAsync(ct);
        }


        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
         => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specs, TKey id, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs);
            return query.FirstOrDefaultAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
         => await dbContext.Set<TEntity>().FindAsync(id, ct);

        #endregion
        public void Add(TEntity entity)
         => dbContext.Set<TEntity>().Add(entity);

        public void Remove(TEntity entity)
         => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
         => dbContext.Set<TEntity>().Update(entity);

        public Task<int> CountAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default)
        {
            return SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs).CountAsync(ct);
        }
    }
}
