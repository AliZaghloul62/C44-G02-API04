using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRepositry<TEntity,TKey>where TEntity : BaseEntity<TKey>
    { 
      
       Task <IEnumerable<TEntity>> GetAllAsync(bool TrackChanges);

        Task<TEntity> GetbyIdAsync(TKey id);

        Task AddAsync (TEntity entity);

        void Delete (TEntity entity);

        void Update (TEntity entity);

        #region For Specifications
        Task<IEnumerable<TEntity>> GetAllWithSpecificationsAsync(Specifications<TEntity> specifications);
        Task<TEntity?> GetByidWithSpecificationsAsync(Specifications<TEntity> specifications);
        #endregion

        Task<int> CountAsync(Specifications<TEntity> specifications);

    }
}
