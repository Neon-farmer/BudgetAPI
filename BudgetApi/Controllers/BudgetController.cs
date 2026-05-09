using BudgetApi.Entities;
using BudgetApi.Middleware;
using BudgetApi.Models;
using BudgetApi.Services;
using BudgetApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Web.Resource;

namespace BudgetApi.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class BudgetController : Controller
    {
        private readonly BudgetService _budgetService;
        private readonly AuthorizationService _authService;
        private readonly PlanService _planService;
        private readonly ILogger<BudgetController> _logger;
        private readonly UserService _userService;

        public BudgetController(
            BudgetService budgetService, 
            AuthorizationService authorizationService, 
            PlanService planService,
            UserService userService,
            ILogger<BudgetController> logger)
        {
            _budgetService = budgetService;
            _authService = authorizationService;
            _planService = planService;
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetBudget()
        {
            var userContext = HttpContext.Items["UserContext"] as UserContext;
            if (userContext == null)
                return Unauthorized();

            var budget = await _budgetService.GetByUserAzureAdIdAsync(userContext.AzureAdUserId);
            if (budget == null)
                return NotFound();

            return Ok(budget);
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateBudget()
        {
            var userContext = HttpContext.Items["UserContext"] as UserContext;
            if (userContext == null)
                return Unauthorized();

            // Handling user creation here for now
            try
            {
                await _userService.GetOrCreateUserAsync(userContext.AzureAdUserId, userContext.Email, userContext.Username);
            }
            catch (Exception ex)
            {
                return Unauthorized();
            }

            Budget? budget;
            try
            {
                budget = await _budgetService.CreateByUserAzureAdIdAsync(userContext.AzureAdUserId);
            }
            catch (Exception ex)
            {
                return Unauthorized();
            }

            return Ok(budget);
        }

        [HttpPost("allocate-income")]
        public async Task<IActionResult> AllocateIncome([FromBody] AllocateIncomeDto dto)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var (_, user) = await _authService.ValidateUserAsync(userId);
            if (user?.BudgetId == null)
            {
                _logger.LogWarning("User {UserId} attempted to allocate income without a budget", userId);
                return Forbid();
            }
            try
            {
                

                var model = new IncomeAllocationModel
                {
                    Amount = dto.Amount,
                    Notes = dto.Notes,
                    Date = dto.Date
                };

                // Pass the userId to the AllocateIncomeAsync method
                var transactions = await _planService.AllocateIncomeAsync(userId, user.BudgetId.Value, model.Amount, model.Notes, model.Date);
                
                _logger.LogInformation("Successfully allocated income of {Amount} for user {UserId}", model.Amount, userId);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error allocating income for user {UserId}", userId);
                return StatusCode(500, "An error occurred while allocating income");
            }
        }

        [HttpPut("settings")]
        public async Task<IActionResult> UpdateBudgetSettings([FromBody] UpdateBudgetSettingsDto settings)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var updatedBudget = await _budgetService.UpdateBudgetSettingsAsync(userId, settings);
                return Ok(updatedBudget);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid budget settings update attempt");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating budget settings");
                return StatusCode(500, "An error occurred while updating budget settings");
            }
        }
    }
}
