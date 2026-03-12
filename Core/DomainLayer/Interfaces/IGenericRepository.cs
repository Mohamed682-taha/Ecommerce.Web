using DomainLayer.Models.ProductModels;

namespace DomainLayer.Interfaces
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> specifications);
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<int> CountAsync(ISpecifications<TEntity,TKey> specifications);
        Task<TEntity?> GetEntityAsync(ISpecifications<TEntity,TKey> specifications);
        Task<TEntity?> GetByIdAsync(int Id);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);
    }
}
