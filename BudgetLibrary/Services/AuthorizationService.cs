using BudgetApi.Entities;
using BudgetApi.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApi.Services
{
    public class AuthorizationService
    {
        private readonly UserRepository _userRepository;
        private readonly BudgetRepository _budgetRepository;
        private readonly TransactionRepository _transactionRepository;
        private readonly PlanRepository _planRepository;
        private readonly EnvelopeRepository _envelopeRepository;
        private readonly ILogger<AuthorizationService> _logger;

        public AuthorizationService(
            UserRepository userRepository,
            BudgetRepository budgetRepository,
            TransactionRepository transactionRepository,
            PlanRepository planRepository,
            EnvelopeRepository envelopeRepository,
            ILogger<AuthorizationService> logger)
        {
            _userRepository = userRepository;
            _budgetRepository = budgetRepository;
            _transactionRepository = transactionRepository;
            _planRepository = planRepository;
            _envelopeRepository = envelopeRepository;
            _logger = logger;
        }

        // Core authorization method
        public async Task<(bool IsAuthorized, User? User)> ValidateUserAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("Authorization failed: userId is null or empty");
                return (false, null);
            }

            var user = await _userRepository.GetByAzureAdUserIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Authorization failed: user not found for userId: {UserId}", userId);
                return (false, null);
            }

            return (true, user);
        }

        // Budget Authorization
        public async Task<bool> UserOwnsBudgetAsync(string userId, int budgetId)
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null) return false;
            return user.BudgetId == budgetId;
        }

        // Transaction Authorization
        public async Task<bool> UserOwnsTransactionAsync(string userId, int transactionId)
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null) return false;

            var transaction = await _transactionRepository.GetByIdAsync(transactionId);
            if (transaction == null)
            {
                _logger.LogWarning("Transaction not found: {TransactionId}", transactionId);
                return false;
            }

            return user.BudgetId == transaction.BudgetId;
        }

        // Plan Authorization
        public async Task<bool> UserOwnsPlanAsync(string userId, int planId)
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null) return false;

            var plan = await _planRepository.GetByIdAsync(planId);
            if (plan == null)
            {
                _logger.LogWarning("Plan not found: {PlanId}", planId);
                return false;
            }

            return user.BudgetId == plan.BudgetId;
        }

        // Envelope Authorization
        public async Task<bool> UserOwnsEnvelopeAsync(string userId, int envelopeId)
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null) return false;

            var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
            if (envelope == null)
            {
                _logger.LogWarning("Envelope not found: {EnvelopeId}", envelopeId);
                return false;
            }

            return user.BudgetId == envelope.BudgetId;
        }

        // Authorization for creating new entities
        public async Task<(bool IsAuthorized, User? User, string? ErrorMessage)> AuthorizeNewEntityAsync(string userId, int budgetId)
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null)
            {
                _logger.LogWarning("Authorization failed: User validation failed for userId: {UserId}", userId);
                return (false, null, "Unauthorized access");
            }

            _logger.LogInformation("User BudgetId: {UserBudgetId}, Requested BudgetId: {RequestedBudgetId}", 
                user.BudgetId, budgetId);

            if (user.BudgetId != budgetId)
            {
                _logger.LogWarning("Budget mismatch - User: {UserId}, UserBudgetId: {UserBudgetId}, RequestedBudgetId: {RequestedBudgetId}",
                    userId, user.BudgetId, budgetId);
                return (false, user, "User does not own this budget");
            }

            return (true, user, null);
        }

        // Generic entity authorization
        public async Task<(bool IsAuthorized, string? ErrorMessage)> AuthorizeEntityActionAsync<T>(string userId, T entity) where T : class
        {
            var (isAuthorized, user) = await ValidateUserAsync(userId);
            if (!isAuthorized || user == null)
                return (false, "Unauthorized access");

            int? entityBudgetId = entity switch
            {
                Transaction t => t.BudgetId,
                Plan p => p.BudgetId,
                Envelope e => e.BudgetId,
                Budget b => b.Id,
                _ => null
            };

            if (entityBudgetId == null || user.BudgetId != entityBudgetId)
                return (false, "User does not own this entity");

            return (true, null);
        }
    }
}
