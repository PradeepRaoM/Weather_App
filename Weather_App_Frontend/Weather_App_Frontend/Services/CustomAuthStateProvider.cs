using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text.Json;

namespace Weather_App_Frontend.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _jsRuntime;
        private const string AuthTokenKey = "authToken"; // your existing key

        public CustomAuthStateProvider(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", AuthTokenKey);

            // No token -> anonymous
            if (string.IsNullOrWhiteSpace(token))
                return AnonymousState();

            // Strip "Bearer " if present
            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                token = token.Substring("Bearer ".Length);

            // Parse claims
            if (!TryParseClaimsFromJwt(token, out var claims))
                return AnonymousState(); // malformed token

            // Expiry check
            if (IsExpired(claims))
            {
                // Optional: clear storage so the app doesn't keep trying with a dead token
                try { await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", AuthTokenKey); } catch { /* ignore */ }
                return AnonymousState();
            }

            // Build principal (with role mapping & name)
            var identity = BuildIdentityWithMappings(claims);
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }

        public async Task<string> GetTokenAsync()
        {
            var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", AuthTokenKey);
            if (string.IsNullOrWhiteSpace(token)) return string.Empty;
            return token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? token.Substring("Bearer ".Length)
                : token;
        }

        public void NotifyUserAuthentication(string rawJwtWithoutBearer)
        {
            if (!TryParseClaimsFromJwt(rawJwtWithoutBearer, out var claims) || IsExpired(claims))
            {
                NotifyUserLogout();
                return;
            }

            var identity = BuildIdentityWithMappings(claims);
            var authState = Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
            NotifyAuthenticationStateChanged(authState);
        }

        public void NotifyUserLogout()
        {
            var authState = Task.FromResult(AnonymousState());
            NotifyAuthenticationStateChanged(authState);
        }

        // ---------- helpers ----------

        private static AuthenticationState AnonymousState()
            => new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        private static ClaimsIdentity BuildIdentityWithMappings(Dictionary<string, object> claims)
        {
            var mapped = new List<Claim>();

            // Common name/email mappings
            if (claims.TryGetValue("name", out var name) && name is not null)
                mapped.Add(new Claim(ClaimTypes.Name, name.ToString()!));
            else if (claims.TryGetValue("preferred_username", out var uname) && uname is not null)
                mapped.Add(new Claim(ClaimTypes.Name, uname.ToString()!));
            else if (claims.TryGetValue("unique_name", out var uname2) && uname2 is not null)
                mapped.Add(new Claim(ClaimTypes.Name, uname2.ToString()!));

            if (claims.TryGetValue("email", out var email) && email is not null)
                mapped.Add(new Claim(ClaimTypes.Email, email.ToString()!));

            // Role(s): "role" or "roles" may be string or array
            AddRoles(mapped, claims);

            // Add remaining claims as-is (avoid duplicating name/email/role)
            foreach (var kv in claims)
            {
                if (kv.Key is "name" or "preferred_username" or "unique_name" or "email" or "role" or "roles")
                    continue;

                var value = kv.Value?.ToString() ?? string.Empty;
                mapped.Add(new Claim(kv.Key, value));
            }

            return new ClaimsIdentity(mapped, authenticationType: "JwtAuth");
        }

        private static void AddRoles(List<Claim> mapped, Dictionary<string, object> claims)
        {
            if (claims.TryGetValue("role", out var roleObj) && roleObj is not null)
                AddRoleValue(mapped, roleObj);

            if (claims.TryGetValue("roles", out var rolesObj) && rolesObj is not null)
                AddRoleValue(mapped, rolesObj);

            static void AddRoleValue(List<Claim> mapped, object value)
            {
                if (value is JsonElement je)
                {
                    if (je.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in je.EnumerateArray())
                            mapped.Add(new Claim(ClaimTypes.Role, item.GetString() ?? string.Empty));
                    }
                    else
                    {
                        mapped.Add(new Claim(ClaimTypes.Role, je.ToString()));
                    }
                }
                else if (value is IEnumerable<object> arr)
                {
                    foreach (var item in arr)
                        mapped.Add(new Claim(ClaimTypes.Role, item?.ToString() ?? string.Empty));
                }
                else
                {
                    mapped.Add(new Claim(ClaimTypes.Role, value.ToString() ?? string.Empty));
                }
            }
        }

        private static bool TryParseClaimsFromJwt(string jwt, out Dictionary<string, object> claims)
        {
            claims = new();
            var parts = jwt.Split('.');
            if (parts.Length < 2) return false;

            try
            {
                var payload = parts[1];
                var jsonBytes = ParseBase64WithoutPadding(payload);
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
                if (dict is null) return false;
                claims = dict;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsExpired(Dictionary<string, object> claims)
        {
            if (!claims.TryGetValue("exp", out var expObj) || expObj is null)
                return false; // if no exp, treat as non-expiring (or choose to reject)

            try
            {
                long expSeconds = expObj is JsonElement je && je.ValueKind == JsonValueKind.Number
                    ? je.GetInt64()
                    : long.Parse(expObj.ToString()!);

                var expUtc = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
                return DateTimeOffset.UtcNow >= expUtc;
            }
            catch
            {
                // If exp malformed, consider it expired
                return true;
            }
        }

        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
