using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Repository.Data;
using Talabat.Repository.Repositories;

namespace Talabat.Repository
{
    public class UnitOfWork : IUnitOfWork
        /*Unit Of work Purpose to avoid creating a huge number of
         * IGenericRepositries with different Type */


    {
        private Hashtable _repositories;
        public UnitOfWork(StoreDbContext context)
        {
            _context = context;
            _repositories=new Hashtable();
        }

        public StoreDbContext _context { get; }


        //Fn with one line could be convertes to arrow fn/ lambda expression

        //public async Task<int> CompleteAsync()
        //{
        //    return await  _context.SaveChangesAsync();
        //}
        public async Task<int> CompleteAsync()=>  await _context.SaveChangesAsync();
        

        public async ValueTask DisposeAsync()=> await _context.DisposeAsync();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var type=typeof(TEntity).Name;
         
            if (!_repositories.ContainsKey(type) ) {
                var repository = new GenericRepository<TEntity>(_context);
                _repositories.Add(type, repository);//Key&value=>Key unique
                //To Avoid Duplicates Repositries to the same type
            }

            return _repositories[type] as IGenericRepository<TEntity>;
        }
    }
}
