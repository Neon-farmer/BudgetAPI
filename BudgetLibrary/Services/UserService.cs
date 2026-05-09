using BudgetApi.Entities;
using BudgetApi.Data;
using BudgetApi.Repositories;
using System.Threading.Tasks;

namespace BudgetApi.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetByIdAsync(userId);
        }

        public async Task<User> GetByAzureAdUserIdAsync(string azureAdUserId)
        {
            return await _userRepository.GetByAzureAdUserIdAsync(azureAdUserId);
        }

        public async Task<User> GetOrCreateUserAsync(string azureAdUserId, string email, string username)
        {
            var user = await _userRepository.GetByAzureAdUserIdAsync(azureAdUserId);
            if (user != null)
            {
                return user;
            }

            user = new User
            {
                AzureADUserId = azureAdUserId,
                Email = email,
                Username = username
            };

            
            await _userRepository.AddAsync(user);            
            return user;
        }
        public async Task<bool> UpdateUserAsync(int userId, string newUsername)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false; // User not found
            }

            user.Username = newUsername;
            await _userRepository.Update(user);
            return true;
        }
    }
}
