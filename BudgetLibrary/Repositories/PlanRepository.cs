using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using BudgetApi.Data;
using BudgetApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BudgetApi.Repositories
{
    public class PlanRepository : IRepository<Plan>
    {


        private readonly AppDbContext _appDbContext;

        public PlanRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync()
        {
            return await _appDbContext.Plans.ToListAsync();
        }

        public async Task<Plan> GetByIdAsync(int Id)
        {
            return await _appDbContext.Plans.FindAsync(Id);
        }

        public async Task AddAsync(Plan entity)
        {
            await _appDbContext.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> Update(Plan entity)
        {
            _appDbContext.Plans.Update(entity);
            var changes = await SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> Delete(Plan entity)
        {
            _appDbContext.Plans.Remove(entity);
            var changes = await _appDbContext.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }
    }
}
