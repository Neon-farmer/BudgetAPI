using BudgetApi.Repositories;
using BudgetApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace BudgetApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(UserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpOptions]
        public IActionResult PreflightRoute()
        {
            return NoContent();
        }

        [HttpGet("{id}")]
        [Authorize]
        [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost("")]
        [Authorize]
        [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
        public async Task<IActionResult> GetOrCreateUser()
        {
            _logger.LogInformation("GetOrCreateUser endpoint called");
            
            // Log all claims for debugging
            var claims = User.Claims.ToList();
            _logger.LogInformation("Token claims: {Claims}", 
                string.Join(", ", claims.Select(c => $"{c.Type}: {c.Value}")));

            // Use nameidentifier claim as the subject identifier
            var userId = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value;
            var username = email;

            _logger.LogInformation("Extracted values - UserId: {UserId}, Email: {Email}, Username: {Username}", 
                userId ?? "null", 
                email ?? "null", 
                username ?? "null");

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Invalid token: Missing required claims. UserId present: {HasUserId}, Email present: {HasEmail}",
                    !string.IsNullOrEmpty(userId),
                    !string.IsNullOrEmpty(email));
                return BadRequest("Invalid token: Missing required claims");
            }

            try
            {
                var user = await _userService.GetOrCreateUserAsync(userId, email, username);
                _logger.LogInformation("User successfully retrieved/created with ID: {UserId}", user.Id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetOrCreateUser while processing userId: {UserId}", userId);
                return StatusCode(500, "An error occurred while processing the request");
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]      
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserRequest request)
        {
            var username = request.Username;
            var user = await _userService.UpdateUserAsync(id, username);
            if (!user)
            {
                return NotFound();
            }
            return Ok(user);
        }

        public class UserRequest
        {
            public string Username { get; set; }
        }
    }
}
