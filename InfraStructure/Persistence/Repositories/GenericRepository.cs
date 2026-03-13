using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;

namespace Persistence.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext _dbContext) : IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> specifications)
        {
            var query = _dbContext.Set<TEntity>();
            return await SpecificationQueryBuilder.CreateQuery<TEntity,TKey>(query,specifications).ToListAsync();
        }

        public async Task<int> CountAsync(ISpecifications<TEntity,TKey> specifications)
        {
            var query = _dbContext.Set<TEntity>();
            return await SpecificationQueryBuilder.CreateQuery<TEntity,TKey>(query,specifications).CountAsync();
        }

        public async Task<TEntity?> GetEntityAsync(ISpecifications<TEntity,TKey> specifications)
        {
            var query = _dbContext.Set<TEntity>();
            return await SpecificationQueryBuilder.CreateQuery<TEntity,TKey>(query,specifications).FirstOrDefaultAsync();
        }

        public async Task AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Remove(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync() => await _dbContext.Set<TEntity>().ToListAsync();
        public async Task<TEntity?> GetByIdAsync(int Id) => await _dbContext.Set<TEntity>().FindAsync(Id);

    }
}
