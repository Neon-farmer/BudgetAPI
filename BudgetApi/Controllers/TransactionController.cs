using BudgetApi.Entities;
using BudgetApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using BudgetApi.Models;

namespace BudgetApi.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class TransactionController : Controller
    {
        private readonly TransactionService _transactionService;
        private readonly AuthorizationService _authService;
        private readonly ILogger<TransactionController> _logger;

        public TransactionController(
            TransactionService transactionService,
            AuthorizationService authService,
            ILogger<TransactionController> logger)
        {
            _transactionService = transactionService;
            _authService = authService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] TransactionDto dto)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                // Get user's budget from authorization service
                var (_, user) = await _authService.ValidateUserAsync(userId);
                if (user?.BudgetId == null)
                    return Forbid();

                var transaction = new Transaction
                {
                    BudgetId = user.BudgetId.Value,  // Use the user's BudgetId instead of requiring it from the DTO
                    EnvelopeId = dto.EnvelopeId,
                    Notes = dto.Notes,
                    Date = dto.Date,
                    Amount = dto.Amount
                };

                var result = await _transactionService.CreateTransactionAsync(userId, transaction);
                return CreatedAtAction(nameof(GetTransaction), new { id = result.Id }, result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                return StatusCode(500, "An error occurred while creating the transaction");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsTransactionAsync(userId, id))
                    return Forbid();

                var transaction = await _transactionService.GetTransactionByIdAsync(userId, id);
                if (transaction == null)
                    return NotFound();

                return Ok(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction");
                return StatusCode(500, "An error occurred while retrieving the transaction");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactionsByEnvelope([FromQuery] int envelopeId)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsEnvelopeAsync(userId, envelopeId))
                    return Forbid();

                var transactions = await _transactionService.GetTransactionsByEnvelopeIdAsync(envelopeId);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for envelope");
                return StatusCode(500, "An error occurred while retrieving the transactions");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] Transaction transaction)
        {
            try
            {
                if (id != transaction.Id)
                    return BadRequest("ID mismatch");

                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (isAuthorized, error) = await _authService.AuthorizeEntityActionAsync(userId, transaction);
                if (!isAuthorized)
                    return Forbid(error);

                var result = await _transactionService.UpdateTransactionAsync(transaction);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid transaction update attempt");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transaction");
                return StatusCode(500, "An error occurred while updating the transaction");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            
            try
            {
                if (!await _authService.UserOwnsTransactionAsync(userId, id))
                {
                    _logger.LogWarning("Unauthorized deletion attempt for transaction {Id}", id);
                    return Forbid();
                }

                var result = await _transactionService.DeleteTransactionAsync(id);
                return result ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete transaction {Id}", id);
                return StatusCode(500, "An error occurred while deleting the transaction");
            }
        }

        private string? GetUserId()
        {
            return User.FindFirst("sub")?.Value ?? 
                   User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
