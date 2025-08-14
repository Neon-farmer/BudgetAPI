using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApi.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync (int id);
        Task AddAsync (T entity);
        Task<bool> Delete(T entity); // Updated
        Task<bool> Update(T entity);
        Task<int> SaveChangesAsync();
    }
}
