using BudgetApi.Models;
using BudgetApi.Services;
using BudgetApi.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace BudgetApi.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class PlanController : ControllerBase
    {
        private readonly PlanService _planService;
        private readonly AuthorizationService _authService;
        private readonly ILogger<PlanController> _logger;

        public PlanController(
            PlanService planService,
            AuthorizationService authService,
            ILogger<PlanController> logger)
        {
            _planService = planService;
            _authService = authService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlan([FromBody] PlanDto dto)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (_, user) = await _authService.ValidateUserAsync(userId);
                if (user?.BudgetId == null)
                    return Forbid();

                var plan = new Plan
                {
                    BudgetId = user.BudgetId.Value,
                    Name = dto.Name,
                    EnvelopeId = dto.EnvelopeId,
                    Priority = dto.Priority,
                    MonthlyAmount = dto.MonthlyAmount,
                    StartDate = dto.StartDate,
                    PlanBalance = 0  // Initialize to 0
                };

                var result = await _planService.CreatePlanAsync(userId, plan);
                return CreatedAtAction(nameof(GetPlan), new { id = result.ID }, result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid plan creation attempt");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating plan");
                return StatusCode(500, "An error occurred while creating the plan");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlan(int id)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var plan = await _planService.GetPlanByIdAsync(userId, id);
                if (plan == null)
                    return NotFound();

                return Ok(plan);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving plan");
                return StatusCode(500, "An error occurred while retrieving the plan");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPlansByBudget([FromQuery] int budgetId)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var plans = await _planService.GetPlansByBudgetIdAsync(userId, budgetId);
                return Ok(plans);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving plans for budget");
                return StatusCode(500, "An error occurred while retrieving the plans");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlan(int id, [FromBody] PlanDto dto)
        {
            try
            {
                if (id != dto.ID)
                    return BadRequest("ID mismatch");

                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (_, user) = await _authService.ValidateUserAsync(userId);
                if (user?.BudgetId == null)
                    return Forbid();

                var plan = new Plan
                {
                    ID = id,
                    BudgetId = user.BudgetId.Value,
                    Name = dto.Name,
                    EnvelopeId = dto.EnvelopeId,
                    Priority = dto.Priority,
                    MonthlyAmount = dto.MonthlyAmount,
                    StartDate = dto.StartDate
                    // PlanBalance is managed by the service
                };

                var result = await _planService.UpdatePlanAsync(userId, plan);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid plan update attempt");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan");
                return StatusCode(500, "An error occurred while updating the plan");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlan(int id)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var result = await _planService.DeletePlanAsync(userId, id);
                return result ? NoContent() : NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting plan");
                return StatusCode(500, "An error occurred while deleting the plan");
            }
        }

        [HttpPut("priorities")]
        public async Task<IActionResult> UpdatePlanPriorities([FromBody] PlanPrioritiesUpdateDto dto)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (_, user) = await _authService.ValidateUserAsync(userId);
                if (user?.BudgetId == null)
                    return Forbid();

                var updatedPlans = await _planService.UpdatePlanPrioritiesAsync(
                    userId, 
                    user.BudgetId.Value, 
                    dto.PlanPriorities);

                return Ok(updatedPlans);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid plan priorities update attempt");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan priorities");
                return StatusCode(500, "An error occurred while updating plan priorities");
            }
        }

        [HttpPost("balances/monthly-update")]
        public async Task<IActionResult> UpdatePlanBalances([FromBody] UpdatePlanBalancesDto dto)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                
                var (_, user) = await _authService.ValidateUserAsync(userId);
                if (user?.BudgetId == null)
                    return Forbid();

                var updatedPlans = await _planService.UpdateAllPlanBalancesAsync(userId, user.BudgetId.Value, dto.Increase);
                return Ok(updatedPlans);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan balances");
                return StatusCode(500, "An error occurred while updating plan balances");
            }
        }

        private string? GetUserId()
        {
            return User.FindFirst("sub")?.Value ?? 
                   User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
