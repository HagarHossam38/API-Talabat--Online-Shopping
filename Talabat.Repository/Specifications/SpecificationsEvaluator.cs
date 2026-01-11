using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;

namespace Talabat.Repository.Specifications
{
    public class SpecificationsEvaluator<TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> InputQuery,ISpecifications<TEntity> Spec)
        { // return Query=> Query Type(IQueryable)
            //InputQuery=> (Mandatory part) => _context.products

            //Implement against interface so we need object from ISpecifications (Where/include)

            var Query = InputQuery; // _context.products
              

            //Where
            if (Spec.Criteria is not null)
            {
                Query= Query.Where(Spec.Criteria);
                //   _context.products .Where(P => P.Id == id)
                
            }
            //Order
            if (Spec.OrderBy is not null)
            {
                Query=Query.OrderBy(Spec.OrderBy);
            }
            if (Spec.OrderByDesc is not null)
            {
                Query = Query.OrderByDescending(Spec.OrderByDesc);
            }
            if (Spec.IsPaginationEnabled)
            {
                Query=Query.Skip(Spec.Skip).Take(Spec.Take);
            }
            //Include
            Query = Spec.Includes.Aggregate(Query,(currentQuery,IncludeExpressions)=> currentQuery.Include(IncludeExpressions));
            //   _context.products .Where(P => P.Id == id). .Include(B => B.Brand).Include(C => C.Category)

            return Query ;
        }
    }
}
