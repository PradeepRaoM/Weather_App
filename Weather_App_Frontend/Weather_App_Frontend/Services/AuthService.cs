using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Weather_App_Frontend.Models;

namespace Weather_App_Frontend.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;
        private const string AuthTokenKey = "authToken";
        private const string UsernameKey = "username";
        private const string AvatarUrlKey = "avatarUrl";
        private const string EmailKey = "email";


        public AuthService(HttpClient httpClient, IJSRuntime jsRuntime)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
        }

        public async Task<bool> Register(string username, string email, string password)
        {
            var payload = new
            {
                Username = username,
                Email = email,
                Password = password
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/register", payload);
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    return true;
                }

                Console.WriteLine($"Registration failed: {result?.Message ?? "No response data."}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Registration error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Login(string email, string password)
        {
            var payload = new
            {
                Email = email,
                Password = password
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", payload);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Login failed: HTTP {response.StatusCode}");
                    return false;
                }

                var jsonString = await response.Content.ReadAsStringAsync();

                AuthResponse? result;
                try
                {
                    result = JsonSerializer.Deserialize<AuthResponse>(jsonString, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to parse JSON: {ex.Message}");
                    Console.WriteLine($"Raw JSON: {jsonString}");
                    return false;
                }

                if (result == null)
                {
                    Console.WriteLine("Login failed: No response data (null result).");
                    return false;
                }

                if (!result.Success || string.IsNullOrEmpty(result.AccessToken))
                {
                    Console.WriteLine($"Login failed: {result.Message ?? "Token missing."}");
                    return false;
                }

                // Store token WITH "Bearer " prefix exactly as received
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", AuthTokenKey, result.AccessToken);

                // Save username if exists
                if (!string.IsNullOrEmpty(result.Username))
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UsernameKey, result.Username);
                }
                else
                {
                    Console.WriteLine("Login warning: Username is null or empty.");
                }
                // Save avatarUrl if available
                if (!string.IsNullOrEmpty(result.AvatarUrl))
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", AvatarUrlKey, result.AvatarUrl);
                }
                else
                {
                    Console.WriteLine("Login info: AvatarUrl is null or empty.");
                }
                //Save email
                if (!string.IsNullOrEmpty(result.Email))
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", EmailKey, result.Email);
                }
                else
                {
                    Console.WriteLine("Login warning: Email is null or empty.");
                }


                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return false;
            }
        }

        public async Task Logout()
        {
            try
            {
                await _httpClient.PostAsync("api/auth/logout", null);
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", AuthTokenKey);
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UsernameKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logout error: {ex.Message}");
            }
        }

        public async Task<bool> IsLoggedIn()
        {
            var token = await GetTokenAsync();
            return !string.IsNullOrEmpty(token);
        }

        public async Task<string?> GetTokenAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", AuthTokenKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTokenAsync error: {ex.Message}");
                return null;
            }
        }

        public async Task<string?> GetUsernameAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UsernameKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetUsernameAsync error: {ex.Message}");
                return null;
            }
        }
        public async Task<string?> GetEmailAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", EmailKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetEmailAsync error: {ex.Message}");
                return null;
            }
        }
    }
}
