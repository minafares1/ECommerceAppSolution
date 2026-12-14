using ECommerce.Application.AppServices.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.InfraStructure.IdentityTokenServices
{
    internal class TokenService : ITokenService
    {
        private readonly JWTSettings _jwtSettings;

        public TokenService(IOptions<JWTSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }
        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var secKey = _jwtSettings.SecretKey;
            if(string.IsNullOrWhiteSpace(secKey))
                throw new InvalidOperationException("JWT secret key is missing.");

            if(secKey.Length < 32)
                throw new InvalidOperationException("JWT secret key Is Too Short");


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));

            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                issuer : _jwtSettings.Issuer,
                audience : _jwtSettings.Audience,
                expires : DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                claims : claims,
                signingCredentials : cred
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
    public class JWTSettings
    {
        public string SecretKey { get; set; } = default!;

        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinutes { get; set; } 
    }

}
