using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.API.DTOs.Auth;
using ProductManagement.API.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                return Ok(new { Message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("verify-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request)
        {
            try
            {
                var result = await _authService.VerifyOtpAsync(request);
                return Ok(new { Message = "OTP verified successfully", Success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Success = false });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] RoleRequest request)
        {
            try
            {
                var result = await _authService.AssignRoleToUserAsync(request);
                return Ok(new { 
                    Message = $"Role '{request.Role}' has been assigned to user '{request.Email}'",
                    Success = true 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Success = false });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("remove-role")]
        public async Task<IActionResult> RemoveRole([FromBody] RoleRequest request)
        {
            try
            {
                var result = await _authService.RemoveRoleFromUserAsync(request);
                return Ok(new { 
                    Message = $"Role '{request.Role}' has been removed from user '{request.Email}'",
                    Success = true 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Success = false });
            }
        }

        [Authorize]
        [HttpGet("user-roles/{email}")]
        public async Task<IActionResult> GetUserRoles(string email)
        {
            try
            {
                var roles = await _authService.GetUserRolesAsync(email);
                return Ok(new { 
                    Email = email,
                    Roles = roles,
                    Success = true 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Success = false });
            }
        }
    }
}