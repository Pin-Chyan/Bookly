using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bookly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IRefreshTokenService refreshTokenService;
        private readonly IConfiguration config;

        public AuthController(IUserService userService, IRefreshTokenService refreshTokenService, IConfiguration config)
        {
            this.userService         = userService;
            this.refreshTokenService = refreshTokenService;
            this.config              = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await this.userService.GetByEmailAsync(dto.Email!);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid credentials.");
            }

            var accessToken  = GenerateJwt(user);
            var refreshToken = await this.refreshTokenService.CreateAsync(user.Id);

            return Ok(new { accessToken, refreshToken });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            var existing = await this.refreshTokenService.ValidateAsync(dto.Token);

            if (existing == null)
            {
                return Unauthorized("Invalid or expired refresh token.");
            }

            var user = await this.userService.GetByIdNoFilterAsync(existing.UserId);

            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            await this.refreshTokenService.RevokeAsync(dto.Token);

            var accessToken  = GenerateJwt(user);
            var refreshToken = await this.refreshTokenService.CreateAsync(user.Id);

            return Ok(new { accessToken, refreshToken });
        }

        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke([FromBody] RefreshTokenRequestDto dto)
        {
            await this.refreshTokenService.RevokeAsync(dto.Token);
            return NoContent();
        }

        private string GenerateJwt(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.config["JwtSettings:Secret"]!));

            var claims = new[]
            {
                new Claim("sub",      user.Id.ToString()),
                new Claim("branchId", user.BranchId.ToString()!),
                new Claim("role",     user.Role.ToString()),
                new Claim("email",    user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: this.config["JwtSettings:Issuer"],
                audience: this.config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(this.config["JwtSettings:ExpiryMinutes"]!)),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
