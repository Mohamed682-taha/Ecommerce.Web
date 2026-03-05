using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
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

        public Expression<Func<TEntity,object>> OrderBy { get; private set; }

        public Expression<Func<TEntity,object>> OrderByDesc { get; private set; }

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool isPaginated { get; set; }

        protected void AddIncludes(Expression<Func<TEntity,object>> includeExpressions) => Expressions.Add(includeExpressions);
        protected void AddOrderBy(Expression<Func<TEntity,object>> expression) => OrderBy = expression;
        protected void AddOrderByDesc(Expression<Func<TEntity,object>> expression) => OrderByDesc = expression;
        protected void AddPagination(int pageSize,int pageIndex)
        {
            isPaginated = true;
            Take = pageSize;
            Skip = ( pageIndex - 1 ) * pageSize;
        }
    }
}
