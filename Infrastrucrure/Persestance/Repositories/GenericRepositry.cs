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
    public class GenericRepositry<TEntity, TKey> : IGenericRepositry<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreContext _storeContext;

        public GenericRepositry(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }
        public async Task AddAsync(TEntity entity)
        {
           await _storeContext.Set<TEntity>().AddAsync(entity);
        }

        public  void Delete(TEntity entity)
        {
           _storeContext.Set<TEntity>().Remove(entity);
        }
        public void Update(TEntity entity)
        {
           _storeContext.Set<TEntity>().Update(entity);
        }
    

        public async Task<TEntity> GetbyIdAsync(TKey id)
        {

          return  await _storeContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges)
        {
            return TrackChanges
                ? await _storeContext.Set<TEntity>().ToListAsync()
                : (IEnumerable<TEntity>)await _storeContext.Set<TEntity>().AsTracking().ToListAsync();
        }

        #region For Specification
        private IQueryable<TEntity> ApplySpecifications(Specifications<TEntity?> specifications)
            => SpecificationEvalutor.GetQuery<TEntity>(_storeContext.Set<TEntity>(), specifications);
        public async Task<IEnumerable<TEntity>> GetAllWithSpecificationsAsync(Specifications<TEntity> specifications)
           
            =>await ApplySpecifications(specifications).ToListAsync();



        public async Task<TEntity?> GetByidWithSpecificationsAsync(Specifications<TEntity> specifications)
       => await ApplySpecifications(specifications).FirstOrDefaultAsync();

        public async Task<int> CountAsync(Specifications<TEntity> specifications)
      => await SpecificationEvalutor.GetQuery(_storeContext.Set<TEntity>(), specifications).CountAsync();

        #endregion
    }
}
