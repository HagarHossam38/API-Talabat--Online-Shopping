using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Core.Specifications;
using Talabat.Repository.Data;
using Talabat.Repository.Specifications;

namespace Talabat.Repository.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        public GenericRepository(StoreDbContext context)//Ask CLR Ro Create object implicitly
        {
            _context = context;
        }

        public StoreDbContext _context { get; }

        public async Task<IReadOnlyList<T>> GetAllAsync()
            
        {
            //Navigational Property (Loading)
            if (typeof(T)== typeof(Product)) {
                return (IReadOnlyList<T>)await _context.products.Include(B=>B.Brand).Include(C => C.Category).OrderBy(P=>P.Name).ToListAsync();
            }
            return await _context.Set<T>().ToListAsync();
        }


        public async Task<T?> GetAsync(int id)
        {
            if (typeof(T) == typeof(Product))
            {
               return await _context.products
                    .Where(P => P.Id==id)
                    .Include(B => B.Brand)
                    .Include(C => C.Category)
                    .FirstOrDefaultAsync() as T ;

                
            }




                return await _context.Set<T>().FindAsync(id);
        }




        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> Spec)
        {
            return await ApplySpecifications(Spec).ToListAsync();
        }

        public async Task<T> GetWithSpecAsync(ISpecifications<T> Spec)
        {

            return await ApplySpecifications(Spec).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountAsync(ISpecifications<T> Spec)
        {
            return await ApplySpecifications(Spec).CountAsync();
        }
        private IQueryable<T> ApplySpecifications(ISpecifications<T> Spec)
        {
            return  SpecificationsEvaluator<T>.GetQuery(_context.Set<T>(),Spec);
        }

        public async Task AddAsync(T Item)
        {
         await   _context.Set<T>().AddAsync(Item);
        }

        public  void UpdateAsync(T Item)
        {
             _context.Set<T>().Update(Item);
        }

        // As the fn is only 1 line=> use arrow method
        public  void DeleteAsync(T Item)=> _context.Set<T>().Remove(Item);
        
    }
}
