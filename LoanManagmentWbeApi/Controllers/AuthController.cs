using LoanManagmentWbeApi.DTOs;
using LoanManagmentWbeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagmentWbeApi.Controllers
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

        // LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var response = _authService.Login(dto.Email, dto.Password);

                if (response == null)
                    return Unauthorized("Invalid email or password");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // REGISTER
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var result = _authService.Register(dto);
            return Ok(new { message = result });
        }

        // CHANGE PASSWORD
        [Authorize]
        [HttpPost("change-password")]
        public IActionResult ChangePassword(ChangePasswordDto dto)
        {
            var result = _authService.ChangePassword(dto.UserId, dto.NewPassword);
            return Ok(new { message = result });
        }
    }
}
