using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
    {
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
        {
        protected readonly TrueTechTaskDbContext _Context;
        public GenericRepository(TrueTechTaskDbContext context)
            {
            _Context = context;
            }
        public async Task AddAsync(TEntity entity)
            {
            await _Context.AddAsync(entity);
            }
        public void Update(TEntity entity)
            {
            _Context.Update(entity);

            }

        public void Delete(TEntity entity)
            {
            _Context.Remove(entity);
            }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool trackChanges = false)
            {
            if ( typeof(TEntity) == typeof(Product) )
                {
                return trackChanges ? await _Context.Set<Product>().Include(p => p.BranchProducts).ThenInclude(bp => bp.Branch).ToListAsync() as IEnumerable<TEntity> : await _Context.Set<Product>().Include(p => p.BranchProducts).ThenInclude(bp => bp.Branch).AsNoTracking().ToListAsync() as IEnumerable<TEntity>;

                }

            return trackChanges ?
                           await _Context.Set<TEntity>().ToListAsync()
                           : await _Context.Set<TEntity>().AsNoTracking().ToListAsync();
            }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, bool trackChanges = false)
            {
            return await ApplySpecification(spec).ToListAsync();
            }
        public async Task<TEntity?> GetAsync(ISpecifications<TEntity, TKey> spec)
            {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
            }

        public async Task<TEntity?> GetBYIdAsync(TKey id)
            {
            if ( typeof(TEntity) == typeof(Product) )
                {
                return await _Context.Products
                    .Include(p => p.BranchProducts)
                    .ThenInclude(bp => bp.Branch)
                    .FirstOrDefaultAsync(p => p.Id.Equals(id)) as TEntity;
                }

            if ( typeof(TEntity) == typeof(Branches) )
                {
                return await _Context.Branches
                    .Include(b => b.BranchProducts)
                    .ThenInclude(bp => bp.Product)
                    .FirstOrDefaultAsync(p => p.Id.Equals(id)) as TEntity;
                }
            if ( typeof(TEntity) == typeof(Orders) )
                {
                return await _Context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(p => p.Id.Equals(id)) as TEntity;
                }

            return await _Context.Set<TEntity>().FindAsync(id);
            }



        private IQueryable<TEntity> ApplySpecification(ISpecifications<TEntity, TKey> spec)
            {
            return SpecificationEvaluator.GetQuery(_Context.Set<TEntity>(), spec);
            }
        public async Task AddRangeAsync(List<TEntity> entities)
        {
            await _Context.AddRangeAsync(entities);
            await _Context.SaveChangesAsync();
        }
    }
    }
