using Domain.Contracts;
using Domain.Entities;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class UintOfWork : IUintOfWork
    {
        private readonly StoreContext _storeContext;
        private readonly Dictionary<string, object> _repositories;

        public UintOfWork(StoreContext storeContext )
        {
            _storeContext = storeContext;
            _repositories = new();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _storeContext.SaveChangesAsync();   
        }

      

        public IGenericRepositry<TEntity, TKey> GetRepositry<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;

            if (_repositories.ContainsKey(typeName))
                return (IGenericRepositry<TEntity, TKey>)_repositories[typeName];

            var repo = new GenericRepositry<TEntity, TKey>(_storeContext);
            _repositories.Add(typeName, repo);

            return repo;
        }
    }
}
