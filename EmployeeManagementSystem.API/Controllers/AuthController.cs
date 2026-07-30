using EmployeeManagementSystem.API.Services;
using EmployeeManagementSystem.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(
            IUserService userService,
            IJwtTokenService jwtTokenService)
        {
            _userService = userService;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userService.AuthenticateAsync(dto.Username, dto.Password);

            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var token = _jwtTokenService.GenerateToken(user.Username, user.Role);

            return Ok(new
            {
                Token = token
            });
        }
    }


}