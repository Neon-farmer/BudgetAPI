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
    public class UserRepository : IRepository<User>
    {
        private readonly AppDbContext _appDbContext;



        public UserRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _appDbContext.Users.ToListAsync();
        }

        public async Task<User> GetByIdAsync(int Id)
        {
            return await _appDbContext.Users.FindAsync(Id);
        }

        public async Task AddAsync(User entity) {
            await _appDbContext.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> Update(User entity)
        {
            _appDbContext.Users.Update(entity);
            var changes = await SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> Delete(User entity) {
            _appDbContext.Users.Remove(entity);
            var changes = await _appDbContext.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<User> GetByAzureAdUserIdAsync(string azureAdUserId)
        {
            return await _appDbContext.Users
                .FirstOrDefaultAsync(u => u.AzureADUserId == azureAdUserId);
        }
    }
}
