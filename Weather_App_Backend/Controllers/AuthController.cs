using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Weather_App_Backend.Models;
using Weather_App_Backend.Services;
using WeatherApp.Services;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly SupabaseService _supabaseService;

        public AuthController(AuthService authService, SupabaseService supabaseService)
        {
            _authService = authService;
            _supabaseService = supabaseService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var registerResponse = await _authService.RegisterAsync(request.Email, request.Password, request.Username);

            if (!registerResponse.Success)
                return BadRequest(new { success = false, message = registerResponse.Message });

            // No login attempt, just return success message and username
            return Ok(new
            {
                success = true,
                message = "Registration successful. Please verify your email.",
                username = request.Username
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var result = await _authService.LoginAsync(loginRequest.Email, loginRequest.Password);

            if (!result.Success || result.User == null)
                return Unauthorized(new { success = false, message = "Login failed" });

            var user = result.User;
            var jwt = result.AccessToken;

            // Check if user exists in Supabase 'users' table
            var userModel = await _supabaseService.GetUserByIdAsync(user.Id);

            if (userModel == null)
            {
                var username = GenerateUsernameFromEmail(user.Email);
                userModel = new UserModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Username = username,
                    AvatarUrl = null
                };
                await _supabaseService.InsertUserAsync(userModel);
            }

            return Ok(new
            {
                success = true,
                accessToken = jwt,
                email = userModel.Email,
                username = userModel.Username,
                avatarUrl = userModel.AvatarUrl
            });
        }

        private string GenerateUsernameFromEmail(string email)
        {
            return email.Split('@')[0] + "_" + Guid.NewGuid().ToString("N").Substring(0, 5);
        }
    }
}
