using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Weather_App_Backend.Services;

namespace Weather_App_Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserCityController : ControllerBase
    {
        private readonly FavoriteCityService _favService;
        private readonly RecentCityService _recentService;

        public UserCityController(FavoriteCityService favService, RecentCityService recentService)
        {
            _favService = favService;
            _recentService = recentService;
        }

        /// <summary>
        /// Retrieves the current user's Supabase ID from the JWT token.
        /// </summary>
        private string GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                // Log or handle as needed
                throw new UnauthorizedAccessException("User ID not found in token. Ensure 'NameIdentifier' claim is set.");
            }

            return userId;
        }

        // ✅ Add Favorite
        [HttpPost("favorite")]
        public async Task<IActionResult> AddFavorite([FromBody] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest(new { message = "City name cannot be empty." });

            var userId = GetUserId();

            if (await _favService.IsCityAlreadyFavoriteAsync(userId, city))
                return Conflict(new { message = "City is already in favorites." });

            await _favService.AddFavoriteAsync(userId, city);
            return Ok(new { message = "City added to favorites." });
        }

        // ✅ Get Favorites
        [HttpGet("favorite")]
        public async Task<IActionResult> GetFavorites()
        {
            var userId = GetUserId();
            var cities = await _favService.GetFavoritesAsync(userId);
            return Ok(cities);
        }

        // ✅ Delete Favorite
        [HttpDelete("favorite")]
        public async Task<IActionResult> DeleteFavorite([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest(new { message = "City name cannot be empty." });

            var userId = GetUserId();
            await _favService.DeleteFavoriteAsync(userId, city);
            return Ok(new { message = "City removed from favorites." });
        }

        // ✅ Check if Favorite Exists
        [HttpGet("favorite/exists")]
        public async Task<IActionResult> IsCityFavorited([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return Ok(false);

            var userId = GetUserId();
            var exists = await _favService.IsCityAlreadyFavoriteAsync(userId, city);
            return Ok(exists);
        }

        // ✅ Add Recent
        [HttpPost("recent")]
        public async Task<IActionResult> AddRecent([FromBody] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest(new { message = "City name cannot be empty." });

            var userId = GetUserId();
            await _recentService.AddRecentAsync(userId, city);
            return Ok(new { message = "City added to recent searches." });
        }

        // ✅ Get Recents
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecents()
        {
            var userId = GetUserId();
            var cities = await _recentService.GetRecentsAsync(userId);
            return Ok(cities);
        }

        // ✅ Delete Recent
        [HttpDelete("recent")]
        public async Task<IActionResult> DeleteRecent([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest(new { message = "City name cannot be empty." });

            var userId = GetUserId();
            await _recentService.DeleteRecentAsync(userId, city);
            return Ok(new { message = "City removed from recent searches." });
        }
    }
}
