using BudgetApi.Entities;
using BudgetApi.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace BudgetApi.Services
{
    public class EnvelopeService
    {
        private readonly EnvelopeRepository _envelopeRepository;
        private readonly TransactionRepository _transactionRepository;
        private readonly ILogger<EnvelopeService> _logger;
        private readonly PlanService _planService;
        private readonly AuthorizationService _authService;  // Add this

        public EnvelopeService(
            EnvelopeRepository envelopeRepository,
            PlanService planService,
            TransactionRepository transactionRepository,
            AuthorizationService authService,     // Add this parameter
            ILogger<EnvelopeService> logger)
        {
            _envelopeRepository = envelopeRepository;
            _planService = planService;
            _transactionRepository = transactionRepository;
            _authService = authService;           // Initialize it
            _logger = logger;
        }

        public async Task<Envelope> GetEnvelopeByIdAsync(int Id) 
        { 
            return await _envelopeRepository.GetByIdAsync(Id);
        }

        public async Task<List<Envelope>> GetEnvelopeByBudgetIDAsync(int BudgetId)
        {
            return await _envelopeRepository.GetEnvelopesByBudgetIdAsync(BudgetId);
        }


        public async Task<Envelope> CreateEnvelope(decimal balance, string name, int budgetId)
        {
            var envelope = new Envelope { BudgetId = budgetId, Name = name, Balance = balance };

            await _envelopeRepository.AddAsync(envelope);
            return envelope;
        }

        public async Task<bool> UpdateEnvelopeAsync(int envelopeId, decimal balance, string name)
        {
            var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);

            if (envelope == null)
            {
                return false; // Envelope not found
            }

            if (name != null) envelope.Name = name;

            await _envelopeRepository.Update(envelope);
            return true;
        }

        public async Task<bool> UpdateEnvelopeNameAsync(int envelopeId, string newName)
        {
            var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
            if (envelope == null) return false;

            envelope.Name = newName;
            await _envelopeRepository.Update(envelope);
            return true;
        }

        public async Task<bool> UpdateEnvelopeBalanceAsync(int envelopeId, decimal amount)
        {
            var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
            if (envelope == null) return false;

            envelope.Balance += amount;
            await _envelopeRepository.Update(envelope);
            return true;
        }


        public async Task<bool> DeleteEnvelopeAsync(string userId, int envelopeId)
        {
            if (!await _authService.UserOwnsEnvelopeAsync(userId, envelopeId))
            {
                _logger.LogWarning("User {UserId} attempted to delete unauthorized envelope {EnvelopeId}", 
                    userId, envelopeId);
                throw new UnauthorizedAccessException("User does not own this envelope");
            }

            try
            {
                var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
                if (envelope == null)
                {
                    _logger.LogWarning("Envelope not found: {EnvelopeId}", envelopeId);
                    return false;
                }

                // First delete associated plans
                await _planService.DeletePlansByEnvelopeIdAsync(envelopeId);

                // Then delete the envelope
                var result = await _envelopeRepository.Delete(envelope);
                if (result)
                {
                    _logger.LogInformation("Deleted envelope {EnvelopeId}", envelopeId);
                }
                else
                {
                    _logger.LogWarning("Failed to delete envelope {EnvelopeId}", envelopeId);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting envelope {EnvelopeId}", envelopeId);
                throw;
            }
        }
    }
}
