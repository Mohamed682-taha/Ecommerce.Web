using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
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

            if ( specifications.OrderBy is not null )
            {
                query = query.OrderBy(specifications.OrderBy);
            }

            if ( specifications.OrderByDesc is not null )
            {
                query = query.OrderByDescending(specifications.OrderByDesc);
            }

            if ( specifications.Expressions.Count > 0 )
            {
                query = specifications.Expressions.Aggregate(query,(currentQuery,includeExpression) => currentQuery.Include(includeExpression));
            }

            if ( specifications.isPaginated )
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }

            return query;
        }
    }
}
