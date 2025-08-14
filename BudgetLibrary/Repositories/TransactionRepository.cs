using BudgetApi.Data;
using BudgetApi.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BudgetApi.Repositories
{
    public class TransactionRepository : IRepository<Entities.Transaction>
    {

        private readonly AppDbContext _appDbContext;

        public TransactionRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Entities.Transaction>> GetAllAsync()
        {
            return await _appDbContext.Transactions.ToListAsync();
        }

        public async Task<Entities.Transaction> GetByIdAsync(int Id)
        {
            return await _appDbContext.Transactions.FindAsync(Id);
        }

        public async Task AddAsync(Entities.Transaction entity)
        {
            await _appDbContext.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> Update(Entities.Transaction entity)
        {
            _appDbContext.Transactions.Update(entity);
            var changes = await SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> Delete(Entities.Transaction entity)
        {
            _appDbContext.Transactions.Remove(entity);
            var changes = await _appDbContext.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }
    }
}
