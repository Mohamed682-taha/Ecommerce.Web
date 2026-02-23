using DomainLayer.Interfaces;
using DomainLayer.Models;
using System.Linq.Expressions;

namespace Service.Specifications
{
    abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        protected BaseSpecifications(Expression<Func<TEntity,bool>>? criteria)
        {
            Criteria = criteria;
        }
        public Expression<Func<TEntity,bool>>? Criteria { get; private set; }

        public List<Expression<Func<TEntity,object>>> Expressions { get; } = [];

        protected void AddIncludes(Expression<Func<TEntity,object>> includeExpressions)
        {
            Expressions.Add(includeExpressions);
        }
    }
}
