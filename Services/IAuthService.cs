using ProductManagement.API.DTOs.Auth;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductManagement.API.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<bool> VerifyOtpAsync(VerifyOtpRequest request);
        Task<bool> AssignRoleToUserAsync(RoleRequest request);
        Task<bool> RemoveRoleFromUserAsync(RoleRequest request);
        Task<List<string>> GetUserRolesAsync(string email);
    }
}