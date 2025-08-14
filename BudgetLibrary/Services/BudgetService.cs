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

        public BudgetService(
            BudgetRepository budgetRepository,
            UserRepository userRepository,
            ILogger<BudgetService> logger,
            EnvelopeRepository envelopeRepository,
            PlanService planService)
        {
            _budgetRepository = budgetRepository;
            _userRepository = userRepository;
            _logger = logger;
            _envelopeRepository = envelopeRepository;
            _planService = planService;
        }

        public async Task<Budget?> GetBudgetByUserIdAsync(string userId)
        {
            var user = await _userRepository.GetByAzureAdUserIdAsync(userId);
            if (user?.BudgetId == null) return null;

            var budget = await _budgetRepository.GetByIdAsync(user.BudgetId.Value);
            if (budget == null) return null;

            // Check if auto plan update is needed
            if (budget.AutoPlan && ShouldUpdatePlanBalances(budget.LastPlanApplied))
            {
                try
                {
                    _logger.LogInformation("Triggering automatic plan balance update for budget {BudgetId}", budget.Id);
                    
                    // Update plan balances
                    await _planService.UpdateAllPlanBalancesAsync(userId, budget.Id, true);
                    
                    // Update LastPlanApplied to current date
                    budget.LastPlanApplied = DateTime.UtcNow;
                    await _budgetRepository.Update(budget);
                    await _budgetRepository.SaveChangesAsync();

                    _logger.LogInformation("Successfully updated plan balances for budget {BudgetId}", budget.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during automatic plan balance update for budget {BudgetId}", budget.Id);
                    // Don't throw - we still want to return the budget even if auto-update fails
                }
            }

            return budget;
        }

        private bool ShouldUpdatePlanBalances(DateTime? lastPlanApplied)
        {
            if (!lastPlanApplied.HasValue)
                return true;  // Never updated before

            var currentDate = DateTime.UtcNow;
            var lastUpdate = lastPlanApplied.Value;

            // Check if last update was in a different month
            return lastUpdate.Year < currentDate.Year || 
                   (lastUpdate.Year == currentDate.Year && lastUpdate.Month < currentDate.Month);
        }

        //public async Task<Budget> GetOrCreateBudgetByUserIDAsync(string userId)
        //{
        //    var budget = await GetBudgetByUserIdAsync(userId);

        //    if (budget != null)
        //    {
        //        return budget;
        //    }

        //    budget = new Budget
        //    {
        //        //TitheEnvelopeID = titheEnvelopeId Need to create logic for titheEnvelope: create tithe envelope on budget creation
        //    };


        //    await _budgetRepository.AddAsync(budget);
        //    return budget;
        //}

        public async Task<Budget> UpdateBudgetSettingsAsync(string userId, UpdateBudgetSettingsDto settings)
        {
            var budget = await GetBudgetByUserIdAsync(userId);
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
