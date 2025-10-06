using Supabase.Gotrue;
using System;
using System.Threading.Tasks;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Services
{
    public class AuthService
    {
        private readonly SupabaseService _supabaseService;

        public AuthService(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
        }

        public async Task<AuthResponse> RegisterAsync(string email, string password, string username)
        {
            var (success, message, token) = await _supabaseService.RegisterUserAsync(email, password);

            if (!success)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = message,
                    AccessToken = null,
                    Username = null
                };
            }

            // ✅ Skip login and just insert user metadata (optional)
            var client = _supabaseService.GetClient();
            var userId = client.Auth.CurrentUser?.Id;

            if (!string.IsNullOrEmpty(userId))
            {
                await _supabaseService.InsertUserIntoUsersTableAsync(userId, email, username);
            }

            return new AuthResponse
            {
                Success = true,
                Message = "Registration successful. Please verify your email.",
                AccessToken = null,
                Username = username
            };
        }

        public async Task<AuthResponse> LoginAsync(string email, string password)
        {
            var (success, message, token) = await _supabaseService.LoginUserAsync(email, password);

            if (!success)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = message,
                    AccessToken = null,
                    Username = null,
                    User = null
                };
            }

            var user = await _supabaseService.GetUserByEmailAsync(email);

            // Auto-create profile if not yet created
            if (user == null)
            {
                var client = _supabaseService.GetClient();
                var userId = client.Auth.CurrentSession?.User?.Id ?? client.Auth.CurrentUser?.Id;
                if (!string.IsNullOrEmpty(userId))
                {
                    user = await _supabaseService.InsertUserIntoUsersTableAsync(userId, email, null);
                }
            }

            return new AuthResponse
            {
                Success = true,
                Message = "Login successful.",
                AccessToken = $"Bearer {token}",
                Username = user?.Username,
                User = user
            };
        }

        public async Task<UserModel> InsertUserIntoUsersTable(string email, string username)
        {
            var userId = _supabaseService.GetClient().Auth.CurrentUser?.Id;
            return await _supabaseService.InsertUserIntoUsersTableAsync(userId, email, username);
        }

        public async Task<string> GetUserIdFromTokenAsync(string token)
        {
            return await _supabaseService.GetUserIdFromTokenAsync(token);
        }

        public async Task<UserModel> ValidateUserAsync(string userId)
        {
            return await _supabaseService.GetUserByIdAsync(userId);
        }

        public async Task<bool> UpdateAvatarAsync(string userId, string avatarUrl)
        {
            return await _supabaseService.UpdateAvatarUrlInDB(userId, avatarUrl);
        }
    }
}
