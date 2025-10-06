using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Weather_App_Frontend;
using Weather_App_Frontend.Services;
using MudBlazor.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ✅ Register AuthMessageHandler to attach token from localStorage
builder.Services.AddScoped<AuthMessageHandler>();

// ✅ HttpClient for authorized API requests
builder.Services.AddHttpClient("AuthorizedClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7172/"); // Replace with your backend URL
})
.AddHttpMessageHandler<AuthMessageHandler>();

// ✅ HttpClient for public APIs (like Unsplash)
builder.Services.AddHttpClient("PublicClient", client =>
{
    client.BaseAddress = new Uri("https://api.unsplash.com/");
});

// ✅ AuthService using AuthorizedClient
builder.Services.AddScoped<IAuthService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = factory.CreateClient("AuthorizedClient");
    var jsRuntime = sp.GetRequiredService<IJSRuntime>();
    return new AuthService(httpClient, jsRuntime);
});

// ✅ WeatherService using AuthorizedClient
builder.Services.AddScoped<WeatherService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new WeatherService(factory.CreateClient("AuthorizedClient"));
});

// ✅ UserCityService using AuthorizedClient
builder.Services.AddScoped<UserCityService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var client = factory.CreateClient("AuthorizedClient");
    return new UserCityService(client);
});

// ✅ UnsplashService using PublicClient
builder.Services.AddScoped<UnsplashService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new UnsplashService(factory.CreateClient("PublicClient"));
});

// ✅ Authentication and Authorization
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddAuthorizationCore();

// ✅ MudBlazor
builder.Services.AddMudServices();

// ✅ Supabase JS Interop
builder.Services.AddScoped<SupabaseJsInterop>();

await builder.Build().RunAsync();
