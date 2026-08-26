using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Common.Models;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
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
        public async Task<ActionResult<Result<AuthModel>>> Register([FromBody] RegisterModel model)
        {
            var result = await _authService.RegisterAsync(model);
            if (!result.IsAuthenticated)
            {
                return BadRequest(Result<AuthModel>.Failure(result.Message ?? "Registration failed."));
            }

            return Ok(Result<AuthModel>.Success(result, "User registered successfully.", 201));
        }

        [HttpPost("login")]
        public async Task<ActionResult<Result<AuthModel>>> Login([FromBody] LoginModel model)
        {
            var result = await _authService.GetTokenAsync(model);
            if (!result.IsAuthenticated)
            {
                return BadRequest(Result<AuthModel>.Failure(result.Message ?? "Invalid credentials."));
            }

            return Ok(Result<AuthModel>.Success(result, "Login successful."));
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<Result<AuthModel>>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var token = request.RefreshToken ?? request.Token;
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(Result<AuthModel>.Failure("Refresh token is required."));
            }

            var result = await _authService.RefreshTokenAsync(token);
            if (!result.IsAuthenticated)
            {
                return BadRequest(Result<AuthModel>.Failure(result.Message ?? "Failed to refresh token."));
            }

            return Ok(Result<AuthModel>.Success(result, "Token refreshed successfully."));
        }

        [Authorize]
        [HttpPost("revoke-token")]
        public async Task<ActionResult<Result>> RevokeToken([FromBody] RevokeTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token))
            {
                return BadRequest(Result.Failure("Token is required."));
            }

            var revoked = await _authService.RevokeTokenAsync(request.Token);
            if (!revoked)
            {
                return BadRequest(Result.Failure("Token is invalid or already revoked."));
            }

            return Ok(Result.Success("Token revoked successfully."));
        }
    }
}
