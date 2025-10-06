using Supabase;
using Supabase.Postgrest;
using Supabase.Postgrest.Attributes;
using System.IdentityModel.Tokens.Jwt;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Services
{
    public class SupabaseService
    {
        private readonly Supabase.Client _client;
        private readonly string _jwtSecret;

        public SupabaseService(IConfiguration configuration)
        {
            var url = configuration["Supabase:Url"];
            var key = configuration["Supabase:ServiceRoleKey"];
            _jwtSecret = configuration["Supabase:JwtSecret"];

            _client = new Supabase.Client(url, key, new SupabaseOptions { AutoConnectRealtime = false });
            _client.InitializeAsync().Wait();
        }

        public Supabase.Client GetClient() => _client;

        public async Task EnsureInitializedAsync()
        {
            await _client.InitializeAsync();
        }

        public async Task<UserModel?> GetUserByIdAsync(string id)
        {
            await EnsureInitializedAsync();

            var response = await _client
                .From<UserModel>()
                .Where(u => u.Id == id)
                .Single();

            return response;
        }

        public async Task<UserModel?> GetUserByEmailAsync(string email)
        {
            await EnsureInitializedAsync();

            var response = await _client
                .From<UserModel>()
                .Filter("email", Supabase.Postgrest.Constants.Operator.Equals, email)
                .Get();

            return response.Models.FirstOrDefault();
        }

        public async Task<(bool Success, string Error)> InsertUserAsync(string id, string email, string username)
        {
            await EnsureInitializedAsync();

            var user = new UserModel
            {
                Id = id,
                Email = email,
                Username = username,
                AvatarUrl = null
            };

            try
            {
                await _client.From<UserModel>().Insert(user);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<UserModel?> InsertUserIntoUsersTableAsync(string userId, string email, string username)
        {
            await EnsureInitializedAsync();

            var user = new UserModel
            {
                Id = userId,
                Email = email,
                Username = username,
                AvatarUrl = null
            };

            var response = await _client.From<UserModel>().Insert(user);
            return response.Models.FirstOrDefault();
        }

        public async Task<(bool Success, string Message, string Token)> LoginUserAsync(string email, string password)
        {
            await EnsureInitializedAsync();

            try
            {
                var session = await _client.Auth.SignIn(email, password);

                if (session != null && !string.IsNullOrEmpty(session.AccessToken))
                    return (true, "Login successful", session.AccessToken);

                return (false, "Invalid credentials", null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Message, string Token)> RegisterUserAsync(string email, string password)
        {
            await EnsureInitializedAsync();

            try
            {
                var session = await _client.Auth.SignUp(email, password);

                if (session != null && !string.IsNullOrEmpty(session.AccessToken))
                    return (true, "Registration successful", session.AccessToken);

                return (true, "Registration initiated. Please verify email.", null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task LogoutAsync()
        {
            await EnsureInitializedAsync();
            await _client.Auth.SignOut();
        }

        public Task<string> GetUserIdFromTokenAsync(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var sub = jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            return Task.FromResult(sub ?? string.Empty);
        }

        public async Task<UserModel?> ValidateUserFromTokenAsync(string token)
        {
            var userId = await GetUserIdFromTokenAsync(token);

            return await GetUserByIdAsync(userId);
        }

        public async Task<bool> UpdateAvatarUrlInDB(string id, string avatarUrl)
        {
            await EnsureInitializedAsync();

            var user = await GetUserByIdAsync(id);
            if (user == null)
                return false;

            user.AvatarUrl = avatarUrl;

            var response = await _client.From<UserModel>().Update(user);
            return response.Models.Any();
        }

        internal async Task InsertUserAsync(UserModel userModel)
        {
            await EnsureInitializedAsync();
            await _client.From<UserModel>().Insert(userModel);
        }
    }
}
