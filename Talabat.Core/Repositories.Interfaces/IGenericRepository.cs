using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;

namespace Talabat.Core.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T: BaseEntity
    {
        Task<T> GetAsync(int id);
        Task<IReadOnlyList<T>> GetAllAsync();

        Task<T> GetWithSpecAsync(ISpecifications<T> Spec);
        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> Spec);
        Task<int> GetCountAsync(ISpecifications<T> Spec);

        Task AddAsync(T Item);
        void UpdateAsync(T Item);
        void DeleteAsync(T Item);
    }
}
