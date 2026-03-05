using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
using Persistence.Data.DbContexts;

namespace Persistence.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string,object> _repositories = [];
        public IGenericRepository<TEntity,TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            //Get type name
            var typeName = typeof(TEntity).Name;
            //check if this type is in my repository
            if ( _repositories.ContainsKey(typeName) )
                return (IGenericRepository<TEntity,TKey>)_repositories[typeName];
            else
            {
                //else create object
                var createdObject = new GenericRepository<TEntity,TKey>(_dbContext);
                //store object in Dictionary
                _repositories[typeName] = createdObject;
                //return object
                return createdObject;
            }

        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
