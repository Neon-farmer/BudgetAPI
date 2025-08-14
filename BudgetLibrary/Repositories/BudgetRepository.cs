using BudgetApi.Data;
using BudgetApi.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApi.Repositories
{
    public class BudgetRepository : IRepository<Budget>
    {
        private readonly AppDbContext _context;

        public BudgetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Delete(Budget entity)
        {
            _context.Budgets.Remove(entity);
            var changes = await _context.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<IEnumerable<Budget>> GetAllAsync()
        {
            return await _context.Budgets.ToListAsync();
        }

        public async Task<Budget> GetByIdAsync(int Id)
        {
            return await _context.Budgets.FindAsync(Id);
        }

        public async Task AddAsync(Budget entity)
        {
            await _context.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> Update(Budget entity)
        {
            _context.Budgets.Update(entity);
            var changes = await SaveChangesAsync();
            return changes > 0;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
