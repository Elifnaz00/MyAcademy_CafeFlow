using CafeFlow.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface IGenericRepository<T>
         where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);

        Task<T?> GetAsync(
            Expression<Func<T, bool>> filter);

        Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null);

        Task<bool> AnyAsync(
            Expression<Func<T, bool>> filter);

        Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null);

        Task AddAsync(T entity);

        Task AddRangeAsync(IEnumerable<T> entities);

        void Update(T entity);

        void Delete(T entity);
    }
}
