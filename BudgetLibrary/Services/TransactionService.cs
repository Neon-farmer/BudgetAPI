using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetApi.Entities;
using BudgetApi.Repositories;
using Microsoft.Extensions.Logging;

namespace BudgetApi.Services
{
    public class TransactionService
    {
        private readonly TransactionRepository _transactionRepository;
        private readonly EnvelopeRepository _envelopeRepository;
        private readonly AuthorizationService _authService;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(
            TransactionRepository transactionRepository,
            EnvelopeRepository envelopeRepository,
            AuthorizationService authService,
            ILogger<TransactionService> logger)
        {
            _transactionRepository = transactionRepository;
            _envelopeRepository = envelopeRepository;
            _authService = authService;
            _logger = logger;
        }

        // Create
        public async Task<Transaction> CreateTransactionAsync(string userId, Transaction transaction)
        {
            var (isAuthorized, user, error) = await _authService.AuthorizeNewEntityAsync(userId, transaction.BudgetId);
            if (!isAuthorized)
                throw new UnauthorizedAccessException(error);

            try
            {
                var envelope = await _envelopeRepository.GetByIdAsync(transaction.EnvelopeId);
                if (envelope == null)
                {
                    _logger.LogError("Envelope not found with ID: {EnvelopeId}", transaction.EnvelopeId);
                    throw new ArgumentException("Envelope not found");
                }

                // Update envelope balance - no validation needed for negative amounts
                envelope.Balance += transaction.Amount;
                await _envelopeRepository.Update(envelope);

                // Save transaction
                await _transactionRepository.AddAsync(transaction);
                
                return transaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction: {Message}", ex.Message);
                throw;
            }
        }

        // Read
        public async Task<Transaction?> GetTransactionByIdAsync(string userId, int id)
        {
            if (!await _authService.UserOwnsTransactionAsync(userId, id))
                throw new UnauthorizedAccessException("User does not own this transaction");

            return await _transactionRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByEnvelopeIdAsync(int envelopeId)
        {
            var transactions = await _transactionRepository.GetAllAsync();
            return transactions.Where(t => t.EnvelopeId == envelopeId);
        }

        // Update
        public async Task<Transaction> UpdateTransactionAsync(Transaction updatedTransaction)
        {
            try
            {
                var existingTransaction = await _transactionRepository.GetByIdAsync(updatedTransaction.Id);
                if (existingTransaction == null)
                {
                    _logger.LogError("Transaction not found with ID: {Id}", updatedTransaction.Id);
                    throw new ArgumentException("Transaction not found");
                }

                // Revert old envelope balance
                var oldEnvelope = await _envelopeRepository.GetByIdAsync(existingTransaction.EnvelopeId);
                if (oldEnvelope != null)
                {
                    oldEnvelope.Balance -= existingTransaction.Amount;
                    await _envelopeRepository.Update(oldEnvelope);
                }

                // Update new envelope balance
                var newEnvelope = await _envelopeRepository.GetByIdAsync(updatedTransaction.EnvelopeId);
                if (newEnvelope == null)
                {
                    _logger.LogError("New envelope not found with ID: {EnvelopeId}", updatedTransaction.EnvelopeId);
                    throw new ArgumentException("New envelope not found");
                }

                newEnvelope.Balance += updatedTransaction.Amount;
                await _envelopeRepository.Update(newEnvelope);

                // Update transaction
                await _transactionRepository.Update(updatedTransaction);
                await _transactionRepository.SaveChangesAsync();

                return updatedTransaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transaction");
                throw;
            }
        }

        // Delete
        public async Task<bool> DeleteTransactionAsync(int id)
        {
            using var scope = _logger.BeginScope("DeleteTransaction {TransactionId}", id);
            
            try
            {
                // First get the transaction
                var transaction = await _transactionRepository.GetByIdAsync(id);
                if (transaction == null)
                {
                    _logger.LogWarning("Transaction {Id} not found for deletion", id);
                    return false;
                }

                // Store transaction details before deletion
                var envelopeId = transaction.EnvelopeId;
                var transactionAmount = transaction.Amount;

                // Delete the transaction first
                var deleteResult = await _transactionRepository.Delete(transaction);
                await _transactionRepository.SaveChangesAsync(); // Ensure transaction deletion is complete

                if (!deleteResult)
                {
                    _logger.LogError("Failed to delete transaction {Id}", id);
                    return false;
                }

                // Now update the envelope balance in a new context operation
                try
                {
                    var envelope = await _envelopeRepository.GetByIdAsync(envelopeId);
                    if (envelope != null)
                    {
                        envelope.Balance -= transactionAmount;
                        await _envelopeRepository.Update(envelope);
                        await _envelopeRepository.SaveChangesAsync();
                        
                        _logger.LogInformation("Successfully updated envelope {EnvelopeId} balance after deleting transaction {Id}", 
                            envelopeId, id);
                    }
                    else
                    {
                        _logger.LogWarning("Envelope {EnvelopeId} not found after deleting transaction {Id}", 
                            envelopeId, id);
                    }
                }
                catch (Exception ex)
                {
                    // Log but don't fail if envelope update fails
                    _logger.LogError(ex, "Failed to update envelope {EnvelopeId} balance after deleting transaction {Id}", 
                        envelopeId, id);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting transaction {Id}", id);
                throw;
            }
        }
    }
}
