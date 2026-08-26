using ShopProject.Application.Common.Models;
using System.Threading.Tasks;

namespace ShopProject.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthModel> GetTokenAsync(LoginModel model);
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);
    }
}
