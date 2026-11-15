using Azure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Dtos;
using ProductApi.Interfaces;
using System.Security.Claims;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService? _authService;
        private readonly ITokenService? _tokenService;
        public AuthController (IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                await _authService!.RegisterAsync(dto);
                return StatusCode(201, new
                {
                    message = "User registered succesfully."
                });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });

            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authService!.ValidateCredentialsAsync(dto);
            if(user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }
            var token = _tokenService!.CreateToken(user);

            var response = new LoginResponseDto
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresInSeconds = 3600
            };
            return Ok(response);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role)
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-test")]
        public IActionResult AdminTest()
        {
            return Ok(new
            {
                message = "Welcome, Admin!"
            });
        }

    }
}
