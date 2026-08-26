using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Common.Models;
using ShopProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IApplicationDbContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager, 
            IConfiguration configuration,
            IApplicationDbContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _context = context;
        }

        public async Task<AuthModel> GetTokenAsync(LoginModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return new AuthModel { Message = "Invalid email or password." };
            }

            return await GenerateAuthModelAsync(user);
        }

        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                return new AuthModel { Message = "Email already exists." };
            }

            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthModel { Message = $"User creation failed: {errors}" };
            }

            await _userManager.AddToRoleAsync(user, "User");
            return await GenerateAuthModelAsync(user);
        }

        public async Task<AuthModel> RefreshTokenAsync(string token)
        {
            var user = await _context.RefreshTokens
                .Include(r => r.User)
                .Where(r => r.Token == token)
                .Select(r => r.User)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return new AuthModel { Message = "Invalid refresh token." };
            }

            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token && r.UserId == user.Id);

            if (refreshToken == null || !refreshToken.IsActive)
            {
                return new AuthModel { Message = "Refresh token is inactive or expired." };
            }

            // Revoke current token on rotation
            refreshToken.RevokedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GenerateAuthModelAsync(user);
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
            if (refreshToken == null || !refreshToken.IsActive)
            {
                return false;
            }

            refreshToken.RevokedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<AuthModel> GenerateAuthModelAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var jwtToken = CreateJwtToken(user, roles);
            var refreshToken = GenerateRefreshToken(user.Id);

            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthModel
            {
                IsAuthenticated = true,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                ExpiresOn = jwtToken.ValidTo,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiration = refreshToken.ExpiresOn,
                Username = user.UserName,
                Email = user.Email,
                Roles = roles.ToList()
            };
        }

        private JwtSecurityToken CreateJwtToken(ApplicationUser user, IList<string> userRoles)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
            var durationInDays = double.TryParse(_configuration["JWT:DurationInDays"], out var days) ? days : 7;

            return new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                expires: DateTime.UtcNow.AddDays(durationInDays),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );
        }

        private static RefreshToken GenerateRefreshToken(string userId)
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                UserId = userId,
                ExpiresOn = DateTime.UtcNow.AddDays(14),
                CreatedOn = DateTime.UtcNow
            };
        }
    }
}
