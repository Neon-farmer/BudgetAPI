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
    public class EnvelopeRepository : IRepository<Envelope>
    {
        private readonly AppDbContext _appDbContext;

        public EnvelopeRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Envelope>> GetAllAsync()
        {
            return await _appDbContext.Envelopes.ToListAsync();
        }

        public async Task<Envelope> GetByIdAsync(int Id)
        {
            return await _appDbContext.Envelopes.FindAsync(Id);
        }

        public async Task AddAsync(Envelope entity)
        {
            await _appDbContext.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> Update(Envelope entity)
        {
            _appDbContext.Envelopes.Update(entity);
            var changes = await SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> Delete(Envelope entity)
        {
            _appDbContext.Envelopes.Remove(entity);
            var changes = await _appDbContext.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<List<Envelope>> GetEnvelopesByBudgetIdAsync(int budgetId) {
        return await _appDbContext.Envelopes
            .Where(e => e.BudgetId == budgetId)
            .ToListAsync();
        }

}
}
