namespace ProductManagement.API.DTOs.Auth
{
    public class RoleRequest
    {
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}