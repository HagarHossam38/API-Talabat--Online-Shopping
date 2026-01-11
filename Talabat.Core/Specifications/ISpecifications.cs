using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Specifications
{
    //Repesent Dynamic Query Syntax that we need to build
    public interface ISpecifications<T> where T : BaseEntity
    {
        public Expression <Func<T,bool>> Criteria { get; set; }//Represent Where
 
        public List<Expression<Func<T,object>>> Includes { get; set; }//Represent Includes
                                                                      // list? because we could have more than one inculde in the query 
        public Expression<Func<T, object>> OrderBy { get; set; }//Represent Orderby (sorting)
        public Expression<Func<T, object>> OrderByDesc { get; set; }//Represent Orderby descending (sorting)


        //Pagination
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPaginationEnabled { get; set; }
    }
}
//Static Query
//_context.products.Include(B => B.Brand).Include(C => C.Category).ToListAsync();
//_context.products.Where(P => P.Id == id).Include(B => B.Brand)  .Include(C => C.Category).FirstOrDefaultAsync() as T;

//Synatx 
//DBContextObject(mandatory).Tablename(mandatory).Where/Include()
//Where => Type bt3aha hwa Expression FunC bta5od mny any type and return bool