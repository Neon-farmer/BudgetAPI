using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetApi.Repositories;
using BudgetApi.Models;
using Microsoft.Extensions.Logging;
using BudgetApi.Entities;

namespace BudgetApi.Services
{
    public class PlanService
    {
        private readonly PlanRepository _planRepository;
        private readonly EnvelopeRepository _envelopeRepository;
        private readonly BudgetRepository _budgetRepository;
        private readonly TransactionService _transactionService;
        private readonly AuthorizationService _authService;
        private readonly ILogger<PlanService> _logger;

        public PlanService(
            PlanRepository planRepository,
            EnvelopeRepository envelopeRepository,
            BudgetRepository budgetRepository,
            TransactionService transactionService,
            AuthorizationService authService,
            ILogger<PlanService> logger)
        {
            _planRepository = planRepository;
            _envelopeRepository = envelopeRepository;
            _budgetRepository = budgetRepository;
            _transactionService = transactionService;
            _authService = authService;
            _logger = logger;
        }

        public async Task<List<Transaction>> AllocateIncomeAsync(string userId, IncomeAllocationModel model, int budgetId)
        {
            return await AllocateIncomeAsync(userId, budgetId, model.Amount, model.Notes, model.Date);
        }

        public async Task<List<Transaction>> AllocateIncomeAsync(string userId, int budgetId, decimal incomeAmount, string notes, DateTime date)
        {
            var transactions = new List<Transaction>();
            var remainingAmount = incomeAmount;

            // Get the budget to check tithe settings and default envelope
            var budget = await _budgetRepository.GetByIdAsync(budgetId);
            if (budget == null)
            {
                _logger.LogError("Budget not found: {BudgetId}", budgetId);
                throw new ArgumentException("Budget not found");
            }

            if (budget.DefaultEnvelopeId == 0)
            {
                _logger.LogError("Budget {BudgetId} has no default envelope configured", budgetId);
                throw new ArgumentException("Budget has no default envelope configured");
            }

            // Verify default envelope exists
            var defaultEnvelope = await _envelopeRepository.GetByIdAsync(budget.DefaultEnvelopeId);
            if (defaultEnvelope == null)
            {
                _logger.LogError("Default envelope {EnvelopeId} not found for budget {BudgetId}", 
                    budget.DefaultEnvelopeId, budgetId);
                throw new ArgumentException($"Default envelope not found");
            }

            // Handle tithe first if enabled
            if (budget.TitheFeatureEnabled && budget.TitheEnvelopeId.HasValue && budget.TithePercentage > 0)
            {
                var titheAmount = incomeAmount * (budget.TithePercentage / 100m);
                if (titheAmount > 0)
                {
                    var titheTransaction = await CreateAllocationTransaction(
                        userId,
                        budgetId,
                        budget.TitheEnvelopeId.Value,
                        titheAmount,
                        $"Tithe allocation: {notes}",
                        date);
            
                    transactions.Add(titheTransaction);
                    remainingAmount -= titheAmount;
                }
            }

            // Get all active plans for this budget, ordered by priority
            var plans = (await _planRepository.GetAllAsync())
                .Where(p => p.BudgetId == budgetId)
                .OrderBy(p => p.Priority)
                .ToList();

            // If no plans or all plan balances are zero, send everything to default envelope
            if (!plans.Any() || plans.All(p => p.PlanBalance <= 0))
            {
                if (remainingAmount > 0)
                {
                    var defaultTransaction = await CreateAllocationTransaction(
                        userId,
                        budgetId,
                        budget.DefaultEnvelopeId,
                        remainingAmount,
                        $"Default allocation: {notes}",
                        date);
            
                    transactions.Add(defaultTransaction);
                    return transactions;
                }
            }

            // Handle regular plans - reduce balances in priority order
            foreach (var plan in plans)
            {
                if (remainingAmount <= 0) break;

                if (plan.PlanBalance <= 0) continue;  // Skip plans with no balance

                // Calculate how much to allocate (up to the plan's current balance)
                var allocation = Math.Min(plan.PlanBalance, remainingAmount);
                remainingAmount -= allocation;

                if (allocation > 0)
                {
                    var transaction = await CreateAllocationTransaction(
                        userId,
                        budgetId,
                        plan.EnvelopeId,
                        allocation,
                        $"Plan allocation - {plan.Name}: {notes}",
                        date);
            
                    transactions.Add(transaction);
                    
                    // Reduce the plan balance by the allocated amount
                    plan.PlanBalance -= allocation;
                    await _planRepository.Update(plan);
                }
            }

            // If there's still money left, send it to the default envelope
            if (remainingAmount > 0)
            {
                var defaultTransaction = await CreateAllocationTransaction(
                    userId,
                    budgetId,
                    budget.DefaultEnvelopeId,
                    remainingAmount,
                    $"Excess to default: {notes}",
                    date);
        
                transactions.Add(defaultTransaction);
            }

            await _planRepository.SaveChangesAsync();
            return transactions;
        }

        private async Task<Transaction> CreateAllocationTransaction(
            string userId,
            int budgetId, 
            int envelopeId, 
            decimal amount, 
            string notes, 
            DateTime date)
        {
            // Verify envelope exists
            var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
            if (envelope == null)
            {
                _logger.LogError("Envelope {EnvelopeId} not found when creating transaction for budget {BudgetId}", 
                    envelopeId, budgetId);
                throw new ArgumentException($"Envelope {envelopeId} not found");
            }

            var transaction = new Transaction
            {
                BudgetId = budgetId,
                EnvelopeId = envelopeId,
                Amount = amount,
                Notes = notes,
                Date = date
            };

            _logger.LogInformation(
                "Creating transaction: BudgetId={BudgetId}, EnvelopeId={EnvelopeId}, Amount={Amount}", 
                budgetId, 
                envelopeId, 
                amount);

         

            return await _transactionService.CreateTransactionAsync(userId, transaction);
        }

        // Create
        public async Task<Plan> CreatePlanAsync(string userId, Plan plan)
        {
            var (isAuthorized, _, error) = await _authService.AuthorizeNewEntityAsync(userId, plan.BudgetId);
            if (!isAuthorized)
                throw new UnauthorizedAccessException(error);

            try
            {
                // Validate envelope belongs to budget
                var envelope = await _envelopeRepository.GetByIdAsync(plan.EnvelopeId);
                if (envelope?.BudgetId != plan.BudgetId)
                {
                    _logger.LogError("Envelope {EnvelopeId} does not belong to budget {BudgetId}", 
                        plan.EnvelopeId, plan.BudgetId);
                    throw new ArgumentException("Envelope does not belong to this budget");
                }

                // Initialize plan balance to 0
                plan.PlanBalance = 0;
                
                await _planRepository.AddAsync(plan);
                await _planRepository.SaveChangesAsync();

                _logger.LogInformation("Created plan {PlanId} for envelope {EnvelopeId}", 
                    plan.ID, plan.EnvelopeId);
                
                return plan;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating plan");
                throw;
            }
        }

        // Read
        public async Task<Plan?> GetPlanByIdAsync(string userId, int planId)
        {
            if (!await _authService.UserOwnsPlanAsync(userId, planId))
            {
                _logger.LogWarning("User {UserId} attempted to access unauthorized plan {PlanId}", 
                    userId, planId);
                throw new UnauthorizedAccessException("User does not own this plan");
            }

            return await _planRepository.GetByIdAsync(planId);
        }

        public async Task<IEnumerable<Plan>> GetPlansByBudgetIdAsync(string userId, int budgetId)
        {
            if (!await _authService.UserOwnsBudgetAsync(userId, budgetId))
            {
                _logger.LogWarning("User {UserId} attempted to access unauthorized budget's plans {BudgetId}", 
                    userId, budgetId);
                throw new UnauthorizedAccessException("User does not own this budget");
            }

            var plans = await _planRepository.GetAllAsync();
            return plans.Where(p => p.BudgetId == budgetId)
                        .OrderBy(p => p.Priority);
        }

        // Update
        public async Task<Plan> UpdatePlanAsync(string userId, Plan updatedPlan)
        {
            if (!await _authService.UserOwnsPlanAsync(userId, updatedPlan.ID))
            {
                _logger.LogWarning("User {UserId} attempted to update unauthorized plan {PlanId}", 
                    userId, updatedPlan.ID);
                throw new UnauthorizedAccessException("User does not own this plan");
            }

            try
            {
                var existingPlan = await _planRepository.GetByIdAsync(updatedPlan.ID);
                if (existingPlan == null)
                {
                    _logger.LogError("Plan not found: {PlanId}", updatedPlan.ID);
                    throw new ArgumentException("Plan not found");
                }

                // Validate envelope belongs to budget
                var envelope = await _envelopeRepository.GetByIdAsync(updatedPlan.EnvelopeId);
                if (envelope?.BudgetId != updatedPlan.BudgetId)
                {
                    _logger.LogError("Envelope {EnvelopeId} does not belong to budget {BudgetId}", 
                        updatedPlan.EnvelopeId, updatedPlan.BudgetId);
                    throw new ArgumentException("Envelope does not belong to this budget");
                }

                // Update plan properties
                existingPlan.Name = updatedPlan.Name;
                existingPlan.EnvelopeId = updatedPlan.EnvelopeId;
                existingPlan.Priority = updatedPlan.Priority;
                existingPlan.MonthlyAmount = updatedPlan.MonthlyAmount;
                // Don't update PlanBalance here as it's managed by income allocation

                await _planRepository.Update(existingPlan);
                await _planRepository.SaveChangesAsync();

                _logger.LogInformation("Updated plan {PlanId}", updatedPlan.ID);
                return existingPlan;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan {PlanId}", updatedPlan.ID);
                throw;
            }
        }

        public async Task<IEnumerable<Plan>> UpdatePlanPrioritiesAsync(string userId, int budgetId, List<PlanPriorityDto> planPriorities)
        {
            if (!await _authService.UserOwnsBudgetAsync(userId, budgetId))
            {
                _logger.LogWarning("User {UserId} attempted to update priorities for unauthorized budget {BudgetId}", 
                    userId, budgetId);
                throw new UnauthorizedAccessException("User does not own this budget");
            }

            try
            {
                var existingPlans = (await _planRepository.GetAllAsync())
                    .Where(p => p.BudgetId == budgetId)
                    .ToList();

                // Validate all plan IDs belong to this budget
                foreach (var priority in planPriorities)
                {
                    if (!existingPlans.Any(p => p.ID == priority.Id))
                    {
                        _logger.LogError("Plan {PlanId} does not belong to budget {BudgetId}", 
                            priority.Id, budgetId);
                        throw new ArgumentException($"Plan {priority.Id} does not belong to this budget");
                    }
                }

                // Batch all updates before saving
                foreach (var priority in planPriorities)
                {
                    var plan = existingPlans.First(p => p.ID == priority.Id);
                    plan.Priority = priority.Priority;
                    await _planRepository.Update(plan);
                }

                // Single SaveChanges for all updates
                await _planRepository.SaveChangesAsync();
                
                _logger.LogInformation("Updated priorities for {Count} plans in budget {BudgetId}", 
                    planPriorities.Count, budgetId);

                // Get fresh copy after all updates
                return (await _planRepository.GetAllAsync())
                    .Where(p => p.BudgetId == budgetId)
                    .OrderBy(p => p.Priority);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan priorities for budget {BudgetId}", budgetId);
                throw;
            }
        }

        // Delete
        public async Task<bool> DeletePlanAsync(string userId, int planId)
        {
            if (!await _authService.UserOwnsPlanAsync(userId, planId))
            {
                _logger.LogWarning("User {UserId} attempted to delete unauthorized plan {PlanId}", 
                    userId, planId);
                throw new UnauthorizedAccessException("User does not own this plan");
            }

            try
            {
                var plan = await _planRepository.GetByIdAsync(planId);
                if (plan == null)
                {
                    _logger.LogWarning("Plan not found: {PlanId}", planId);
                    return false;
                }

                var result = await _planRepository.Delete(plan);
                if (result)
                {
                    _logger.LogInformation("Deleted plan {PlanId}", planId);
                }
                else
                {
                    _logger.LogWarning("Failed to delete plan {PlanId}", planId);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting plan {PlanId}", planId);
                throw;
            }
        }

        // Add this method to PlanService
        public async Task<bool> DeletePlansByEnvelopeIdAsync(int envelopeId)
        {
            try
            {
                var plans = (await _planRepository.GetAllAsync())
                    .Where(p => p.EnvelopeId == envelopeId)
                    .ToList();

                foreach (var plan in plans)
                {
                    await _planRepository.Delete(plan);
                }

                _logger.LogInformation("Deleted {Count} plans for envelope {EnvelopeId}", 
                    plans.Count, envelopeId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting plans for envelope {EnvelopeId}", envelopeId);
                throw;
            }
        }

        public async Task<IEnumerable<Plan>> UpdateAllPlanBalancesAsync(string userId, int budgetId, bool increase)
        {
            if (!await _authService.UserOwnsBudgetAsync(userId, budgetId))
            {
                _logger.LogWarning("User {UserId} attempted to update plan balances for unauthorized budget {BudgetId}",
                    userId, budgetId);
                throw new UnauthorizedAccessException("User does not own this budget");
            }

            try
            {
                var plans = (await _planRepository.GetAllAsync())
                    .Where(p => p.BudgetId == budgetId)
                    .OrderBy(p => p.Priority)
                    .ToList();

                foreach (var plan in plans)
                {
                    if (increase)
                    {
                        plan.PlanBalance += plan.MonthlyAmount;
                    }
                    else
                    {
                        // Ensure balance doesn't go below zero
                        var newBalance = plan.PlanBalance - plan.MonthlyAmount;
                        plan.PlanBalance = Math.Max(0, newBalance);
                    }
                    await _planRepository.Update(plan);
                }

                await _planRepository.SaveChangesAsync();

                _logger.LogInformation("{Action} balances for {Count} plans in budget {BudgetId}",
                    increase ? "Increased" : "Decreased",
                    plans.Count,
                    budgetId);

                // Get fresh copy after updates
                return (await _planRepository.GetAllAsync())
                    .Where(p => p.BudgetId == budgetId)
                    .OrderBy(p => p.Priority);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan balances for budget {BudgetId}", budgetId);
                throw;
            }
        }
    }
}
