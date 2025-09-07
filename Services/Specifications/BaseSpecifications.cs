using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;

namespace Services.Specifications
{
    public class BaseSpecifications<TEntity, TKay> : ISpecifications<TEntity, TKay> where TEntity : BaseEntity<TKay>
    {
        public Expression<Func<TEntity, bool>>? Criteria { get ; set; }
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get ; set ; } = new List<Expression<Func<TEntity, object>>>();
        public Expression<Func<TEntity, object>>? OrderBy { get; set; }
        public List<string> ThenIncludeStrings { get; set; } = new(); 

        public Expression<Func<TEntity, object>>? OrderByDescending { get ; set ; }
        public int Skip { get ; set ; }
        public int Take { get; set ; }
        public bool IsPagination { get ; set ; }

        public BaseSpecifications(Expression<Func<TEntity,bool>> expression)
        {
            Criteria = expression;
        }

        protected void AddInclude(Expression<Func<TEntity, object>> expression)
        {
            IncludeExpressions.Add(expression);
        }
        protected void AddThenInclude(string navigationPath)
        {
            ThenIncludeStrings.Add(navigationPath);
        }
        protected void AddOrderBy(Expression<Func<TEntity, object>> expression)
        {
            OrderBy = expression;
        }
        protected void AddOrderByDescending(Expression<Func<TEntity, object>> expression)
        {
            OrderByDescending = expression;
        }
        protected void ApplyPagination(int PageSize, int PageIndex)
        {
            
            IsPagination = true;
            Skip = (PageIndex - 1) * PageSize;
            Take = PageSize;
        }
    }
}
