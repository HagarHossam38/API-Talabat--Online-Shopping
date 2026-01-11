using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Specifications
{
    public class BaseSpecifications<T> : ISpecifications<T> where T : BaseEntity
    {
        // Those object refrence to null so we need to initialize it
        public Expression<Func<T, bool>> Criteria { get; set; } = null;
        public List<Expression<Func<T, object>>> Includes { get ; set ; }= new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>> OrderBy { get; set; } = null;//=null? to make it optional
        public Expression<Func<T, object>> OrderByDesc { get; set ; } = null;


        //Pagination
        public int Skip { get; set; }
        public int Take { get; set ; }
        public bool IsPaginationEnabled { get; set ; }

        public BaseSpecifications() { 
        ////if we used this constructor it will create an empty list of includes
        // //(That's means we don't have include in our query, but if we need we will add one to the list)
        //    Includes= new List<Expression<Func<T, object>>> ();
        //    //and make Criteria=null (That's means we don't have Where in our query)
        //    Criteria = null;
        }

        public BaseSpecifications(Expression<Func<T, bool>> CriteriaExpression)
        {
            //Empty Include list

            //and make Criteria!=null 
            Criteria = CriteriaExpression;//Filtration
        }
        public void AddOrderBy(Expression<Func<T, object>> OrderByExpression)
        {
            OrderBy = OrderByExpression;
        }

        public void AddOrderByDesc(Expression<Func<T, object>> OrderByDescExpression)
        {
            OrderBy = OrderByDescExpression;
        }

        public void ApplyPagination(int skip,int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }
    }
}
