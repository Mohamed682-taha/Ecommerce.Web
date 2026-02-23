using DomainLayer.Models;
using System.Linq.Expressions;

namespace DomainLayer.Interfaces
{
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        // contain property that describe dynamic parts of the query
        Expression<Func<TEntity,bool>>? Criteria { get; }
        List<Expression<Func<TEntity,object>>> Expressions { get; }
    }
}
