using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Managament.Data;
using Managament.DTO.Request;
using Managament.DTO.Response;
using Managament.Models.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Managament.Services.Auth;

public class AuthService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly JwtSettings _jwtSetting;

    public AuthService (ApplicationDbContext applicationDbContext, JwtSettings jwtSetting)
        {
            _dbContext = applicationDbContext;
            _jwtSetting = jwtSetting;
        }

    public async Task<LoginResponse> login ([FromBody] LoginRequest request)
    {
        if (request == null) {
                return null;
            }
            var user = await _dbContext.accountUsers.FirstOrDefaultAsync(x => x.Email == request.Email);
            if (user == null) {
                return null;
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!isValid) {
                return null;
            }

            var token = GenerateToken(user);
            var refreshToken = new RefreshToken
            {
                JwtId = token.TokenId, 
                IsUsed = false,
                IsRevoked = false,
                UserId = user.Id,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(30), 
                Token = GenerateRefreshToken()
            };

            await _dbContext.refreshTokens.AddAsync(refreshToken);
            await _dbContext.SaveChangesAsync();

            return new LoginResponse
            {
                AccessToken = token.TokenString,
                RefreshToken = refreshToken.Token
            };
    }

    public async Task<bool> Logout(string refreshToken)
    {   
        var storedToken = await _dbContext.refreshTokens.FirstOrDefaultAsync(x => x.Token == refreshToken);
        if(storedToken == null)
        {
            return false;
        }

        storedToken.IsRevoked = true;
        _dbContext.refreshTokens.Update(storedToken);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<ApiResponse<LoginResponse>> RenewToken(string accessToken, string refreshToken)
    {
        var principal = GetPrincipalFromExpiredToken(accessToken);
        if (principal == null) 
        {
            return null;
        }
        var jti = principal.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;
        var storedToken = await _dbContext.refreshTokens.FirstOrDefaultAsync(x => x.Token == refreshToken);

        if (storedToken == null) return ApiResponse<LoginResponse>.Fail("1001", "Refresh Token not exist");
        if (storedToken.IsUsed) return ApiResponse<LoginResponse>.Fail("1001", "Refresh Token is used");
        if (storedToken.IsRevoked) return ApiResponse<LoginResponse>.Fail("1001", "Refresh Token is revoke");
        if (storedToken.ExpiryDate < DateTime.UtcNow) return ApiResponse<LoginResponse>.Fail("1001", "Refresh Token hết hạn");

        if (storedToken.JwtId != jti)
        {
            return ApiResponse<LoginResponse>.Fail("1001", "Refresh Token not match");
        }

        storedToken.IsUsed = true;
        _dbContext.refreshTokens.Update(storedToken);
        await _dbContext.SaveChangesAsync();

        var user = await _dbContext.accountUsers.FirstOrDefaultAsync(x => x.Id == storedToken.UserId);
        var newTokenResult = GenerateToken(user);
        
        var newRefreshToken = new RefreshToken
        {
            JwtId = newTokenResult.TokenId,
            UserId = user.Id,
            Token = GenerateRefreshToken(), 
            IsUsed = false,
            IsRevoked = false,
            AddedDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };
        
        await _dbContext.refreshTokens.AddAsync(newRefreshToken);
        await _dbContext.SaveChangesAsync();

        var data = new LoginResponse
        {
            AccessToken = newTokenResult.TokenString,
            RefreshToken = newRefreshToken.Token
        };

        return  ApiResponse<LoginResponse>.Ok(data, "Token mới", "1000");
    }

    private TokenResponse GenerateToken(AccountUser user)
        {
            var claims = new List<Claim>
            {
                new Claim("id", user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSetting.DurationInMinutes),
                signingCredentials: creds
                );
            return new TokenResponse
            {
                TokenId = token.Id,
                TokenString = new JwtSecurityTokenHandler().WriteToken(token)
            };
        }

    private string GenerateRefreshToken()
    {
        var random = new byte[32];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            rng.GetBytes(random);
            return Convert.ToBase64String(random);
        }
    }

    // kiểm tra token
    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false, 
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.Key)),
            ValidateLifetime = false 
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken || 
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token");
        }

        return principal;
    }
}
