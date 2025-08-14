using BudgetApi.Entities;
using BudgetApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace BudgetApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class EnvelopeController : ControllerBase
    {
        private readonly EnvelopeService _envelopeService;
        private readonly AuthorizationService _authService;
        private readonly ILogger<EnvelopeController> _logger;

        public EnvelopeController(
            EnvelopeService envelopeService,
            AuthorizationService authService,
            ILogger<EnvelopeController> logger)
        {
            _envelopeService = envelopeService;
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllByBudgetIdAsync([FromQuery] int budgetId)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsBudgetAsync(userId, budgetId))
                {
                    _logger.LogWarning("Unauthorized access attempt to budget {BudgetId}", budgetId);
                    return Forbid();
                }

                var envelopes = await _envelopeService.GetEnvelopeByBudgetIDAsync(budgetId);
                if (envelopes.Count < 1)
                {
                    return NotFound();
                }
                return Ok(envelopes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving envelopes for budget {BudgetId}", budgetId);
                return StatusCode(500, "An error occurred while retrieving envelopes");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByEnvelopeID(int id)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsEnvelopeAsync(userId, id))
                {
                    _logger.LogWarning("Unauthorized access attempt to envelope {EnvelopeId}", id);
                    return Forbid();
                }

                var envelope = await _envelopeService.GetEnvelopeByIdAsync(id);
                if (envelope == null)
                    return NotFound();

                return Ok(envelope);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving envelope {EnvelopeId}", id);
                return StatusCode(500, "An error occurred while retrieving the envelope");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnvelope([FromBody] EnvelopeRequest request)
        {
            try
            {
                if (request == null || request.BudgetId <= 0 || string.IsNullOrEmpty(request.EnvelopeName))
                {
                    _logger.LogWarning("Invalid envelope creation request");
                    return BadRequest("Invalid request data.");
                }

                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (isAuthorized, _, error) = await _authService.AuthorizeNewEntityAsync(userId, request.BudgetId);
                if (!isAuthorized)
                {
                    _logger.LogWarning("Unauthorized envelope creation attempt for budget {BudgetId}", request.BudgetId);
                    return Forbid(error);
                }

                var envelope = await _envelopeService.CreateEnvelope(
                    request.EnvelopeBalance,
                    request.EnvelopeName,
                    request.BudgetId);

                if (envelope == null)
                {
                    return BadRequest("Invalid request data.");
                }

                return Ok(envelope);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating envelope");
                return StatusCode(500, "An error occurred while creating the envelope");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnvelope(int id, [FromBody] EnvelopeRequest request)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsEnvelopeAsync(userId, id))
                {
                    _logger.LogWarning("Unauthorized envelope update attempt for envelope {EnvelopeId}", id);
                    return Forbid();
                }

                var result = await _envelopeService.UpdateEnvelopeNameAsync(id, request.EnvelopeName);
                if (!result)
                {
                    return NotFound();
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating envelope {EnvelopeId}", id);
                return StatusCode(500, "An error occurred while updating the envelope");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnvelope(int id)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                if (!await _authService.UserOwnsEnvelopeAsync(userId, id))
                {
                    _logger.LogWarning("Unauthorized envelope deletion attempt for envelope {EnvelopeId}", id);
                    return Forbid();
                }

                var result = await _envelopeService.DeleteEnvelopeAsync(userId, id);
                return result ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting envelope {EnvelopeId}", id);
                return StatusCode(500, "An error occurred while deleting the envelope");
            }
        }

        public class EnvelopeRequest
        {
            public int BudgetId { get; set; }
            public string EnvelopeName { get; set; }
            public decimal EnvelopeBalance { get; set; }
        }
    }
}
