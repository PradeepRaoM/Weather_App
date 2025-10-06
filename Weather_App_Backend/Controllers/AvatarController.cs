using Microsoft.AspNetCore.Mvc;
using Weather_App_Backend.Models;
using Weather_App_Backend.Services;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvatarController : ControllerBase
    {
        private readonly AuthService _authService;

        public AvatarController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("update-avatar")]
        public async Task<IActionResult> UpdateAvatar([FromBody] AvatarRequest request)
        {
            string userId = await _authService.GetUserIdFromTokenAsync(request.Token);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { error = "Invalid token or user not found." });

            UserModel user = await _authService.ValidateUserAsync(userId);
            if (user == null)
                return BadRequest(new { error = "User validation failed." });

            bool updated = await _authService.UpdateAvatarAsync(userId, request.AvatarUrl);
            if (!updated)
                return BadRequest(new { error = "Failed to update avatar." });

            return Ok(new { message = "Avatar updated successfully." });
        }
    }
}
