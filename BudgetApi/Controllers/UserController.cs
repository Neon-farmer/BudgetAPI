using BudgetApi.Repositories;
using BudgetApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace BudgetApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")] //GET
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost("")] //POST
        public async Task<IActionResult> GetOrCreateUser()
        {
            // These use the built in User class to extract claims from the token in the auth header
            var userId = User.FindFirst("sub")?.Value;
            var email = User.FindFirst("upn")?.Value;
            var username = User.FindFirst("upn")?.Value; // default username for new users

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(email))
            {
                return BadRequest("Invalid token: Missing required claims");
            }

            var user = await _userService.GetOrCreateUserAsync(userId, email, username);

            return Ok(user);
        }

        [HttpPut("{id}")] //PUT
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

        //NO DELETE
        public class UserRequest
        {
            public string Username { get; set; }
        }
    }
}
