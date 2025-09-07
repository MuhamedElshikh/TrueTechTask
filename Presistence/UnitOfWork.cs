using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Repositories;

namespace Presistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private TrueTechTaskDbContext _Context;
        private readonly ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(TrueTechTaskDbContext context ) 
        {
            _Context = context;
            _repositories = new ConcurrentDictionary<string, object>();
        }
        public IGenericRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
               => (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(typeof(TEntity).Name, new GenericRepository<TEntity, TKey>(_Context));
        

        public async Task<int> SaveChangesAsync()
        {
          return await  _Context.SaveChangesAsync();
        }
    }
}
