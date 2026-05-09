        using Azure.Core;
        using BudgetApi.Entities;
        using BudgetApi.Models;
        using BudgetApi.Repositories;
        using Microsoft.Extensions.Logging;
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Text;
        using System.Threading.Tasks;

        namespace BudgetApi.Services
{
    public class BudgetService
    {
        private readonly BudgetRepository _budgetRepository;
        private readonly UserRepository _userRepository;
        private readonly ILogger<BudgetService> _logger;
        private readonly EnvelopeRepository _envelopeRepository;
        private readonly PlanService _planService;
        private readonly TransactionRepository _transactionRepository;

        public BudgetService(
            BudgetRepository budgetRepository,
            UserRepository userRepository,
            ILogger<BudgetService> logger,
            EnvelopeRepository envelopeRepository,
            PlanService planService,
            TransactionRepository transactionRepository)
        {
            _userRepository = userRepository;
            _budgetRepository = budgetRepository;
            _envelopeRepository = envelopeRepository;
            _planService = planService;
            _logger = logger;
            _transactionRepository = transactionRepository;
        }

        public async Task<Budget?> GetByUserAzureAdIdAsync(string AzureAduserId)
        {
            var user = await _userRepository.GetByAzureAdUserIdAsync(AzureAduserId);
            if (user?.BudgetId == null) return null;

            var budget = await _budgetRepository.GetByIdAsync(user.BudgetId.Value);
            if (budget == null) return null;

            // Check if auto plan update is needed
            if (budget.AutoPlan && ShouldUpdatePlanBalances(budget.LastPlanApplied))
            {
                try
                {
                    await _plan_service_UpdateAllPlanBalancesSafe(AzureAduserId, budget.Id);

                    // Update LastPlanApplied to current date
                    budget.LastPlanApplied = DateTime.UtcNow;
                    await _budgetRepository.Update(budget);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during automatic plan balance update for budget {BudgetId}", budget.Id);
                }
            }

            return budget;
        }

        // helper to call plan update while suppressing exceptions from UpdateAllPlanBalancesAsync
        private async Task _plan_service_UpdateAllPlanBalancesSafe(string userId, int budgetId)
        {
            try
            {
                await _planService.UpdateAllPlanBalancesAsync(userId, budgetId, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan balances for budget {BudgetId}", budgetId);
                throw;
            }
        }

        private bool ShouldUpdatePlanBalances(DateTime? lastPlanApplied)
        {
            // Null means we have no record of the last application — treat as "needs update"
            if (!lastPlanApplied.HasValue)
                return true;

            var currentDate = DateTime.UtcNow;
            var lastUpdate = lastPlanApplied.Value;

            // Check if last update was in a different month
            return lastUpdate.Year < currentDate.Year ||
                   (lastUpdate.Year == currentDate.Year && lastUpdate.Month < currentDate.Month);
        }

        public async Task<Budget> CreateByUserAzureAdIdAsync(string AzureAdUserId)
        {
            // If user already has a budget, return it
            var existingBudget = await GetByUserAzureAdIdAsync(AzureAdUserId);
            if (existingBudget != null)
            {
                return existingBudget;
            }

            Budget newBudget;
            try
            {
                newBudget = new Budget();
                await _budgetRepository.AddAsync(newBudget);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new budget for user {UserId}", AzureAdUserId);
                throw;
            }

            // update the user with the new budget ID
            var user = await _user_repository_GetByAzureAdUserIdSafe(AzureAdUserId);
            if (user == null)
            {
                _logger.LogError("User not found when creating budget for AzureAdUserId {UserId}", AzureAdUserId);
                throw new ArgumentException("User not found");
            }

            user.BudgetId = newBudget.Id;
            var updateResult = await _userRepository.Update(user);
            if (!updateResult)
            {
                _logger.LogWarning("Failed to persist BudgetId for user {UserId}", AzureAdUserId);
            }

            return newBudget;
        }

        private async Task<User> _user_repository_GetByAzureAdUserIdSafe(string azureAdUserId)
        {
            try
            {
                return await _userRepository.GetByAzureAdUserIdAsync(azureAdUserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId}", azureAdUserId);
                throw;
            }
        }

        public async Task<Budget> UpdateBudgetSettingsAsync(string userId, UpdateBudgetSettingsDto settings)
        {
            var budget = await GetByUserAzureAdIdAsync(userId);
            if (budget == null)
            {
                _logger.LogError("Budget not found for user {UserId}", userId);
                throw new ArgumentException("Budget not found");
            }

            try
            {
                // Validate default envelope exists and belongs to this budget
                var defaultEnvelope = await _envelopeRepository.GetByIdAsync(settings.DefaultEnvelopeId);
                if (defaultEnvelope == null || defaultEnvelope.BudgetId != budget.Id)
                {
                    _logger.LogError("Invalid default envelope {EnvelopeId} for budget {BudgetId}",
                        settings.DefaultEnvelopeId, budget.Id);
                    throw new ArgumentException("Invalid default envelope");
                }

                // Validate tithe envelope if enabled
                if (settings.TitheFeatureEnabled && settings.TitheEnvelopeId.HasValue)
                {
                    var titheEnvelope = await _envelopeRepository.GetByIdAsync(settings.TitheEnvelopeId.Value);
                    if (titheEnvelope == null || titheEnvelope.BudgetId != budget.Id)
                    {
                        _logger.LogError("Invalid tithe envelope {EnvelopeId} for budget {BudgetId}",
                            settings.TitheEnvelopeId, budget.Id);
                        throw new ArgumentException("Invalid tithe envelope");
                    }
                }

                // Validate tithe percentage
                if (settings.TitheFeatureEnabled && (settings.TithePercentage <= 0 || settings.TithePercentage > 100))
                {
                    _logger.LogError("Invalid tithe percentage: {Percentage}", settings.TithePercentage);
                    throw new ArgumentException("Tithe percentage must be between 1 and 100");
                }

                // Update budget settings
                if (settings.AutoPlan && budget.LastPlanApplied is null)
                {
                    budget.LastPlanApplied = DateTime.UtcNow;
                }
                budget.DefaultEnvelopeId = settings.DefaultEnvelopeId;
                budget.TitheFeatureEnabled = settings.TitheFeatureEnabled;
                budget.TitheEnvelopeId = settings.TitheFeatureEnabled ? settings.TitheEnvelopeId : null;
                budget.TithePercentage = settings.TitheFeatureEnabled ? settings.TithePercentage : 0;
                budget.AutoPlan = settings.AutoPlan;

                _logger.LogInformation("Updating budget {BudgetId} settings - AutoPlan: {AutoPlan}",
                    budget.Id, settings.AutoPlan);

                await _budgetRepository.Update(budget);
                await _budgetRepository.SaveChangesAsync();

                _logger.LogInformation("Updated settings for budget {BudgetId}", budget.Id);

                return budget;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating budget settings for user {UserId}", userId);
                throw;
            }
        }
    }
}
