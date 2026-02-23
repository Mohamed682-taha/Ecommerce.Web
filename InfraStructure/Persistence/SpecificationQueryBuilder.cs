using DomainLayer.Interfaces;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    static class SpecificationQueryBuilder
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery,ISpecifications<TEntity,TKey> specifications)
        where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            if ( specifications.Criteria is not null )
            {
                query = query.Where(specifications.Criteria);
            }
            if ( specifications.Expressions.Count > 0 )
            {
                query = specifications.Expressions.Aggregate(query,(currentQuery,includeExpression) => currentQuery.Include(includeExpression));
            }
            return query;
        }
    }
}
