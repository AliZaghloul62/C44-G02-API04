using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IUintOfWork
    {

        public Task<int> SaveChangesAsync();

        IGenericRepositry<TEntity, TKey> GetRepositry<TEntity, TKey>() where TEntity : BaseEntity<TKey>; 

    }
}
