using System.Threading.Tasks;
using Weather_App_Frontend.Models;

namespace Weather_App_Frontend.Services
{
    public interface IAuthService
    {
        Task<bool> Register(string username, string email, string password);
        Task<bool> Login(string email, string password);
        Task Logout();
        Task<bool> IsLoggedIn();
        Task<string?> GetTokenAsync();
        Task<string?> GetUsernameAsync(); // ? added
         // ? added
    }
}
