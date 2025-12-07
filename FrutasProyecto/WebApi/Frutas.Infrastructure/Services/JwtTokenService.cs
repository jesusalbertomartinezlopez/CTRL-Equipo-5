using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Frutas.Infrastructure.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expirationMinutes;

        public JwtTokenService(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _secretKey = configuration["JwtSettings:SecretKey"] ?? "SuperSecretoDe256bitsParaJWT";
            _issuer = configuration["JwtSettings:Issuer"] ?? "FrutasAPI.Issuer";
            _audience = configuration["JwtSettings:Audience"] ?? "FrutasAPI.Audience";
            if (!int.TryParse(configuration["JwtSettings:ExpirationMinutes"], out _expirationMinutes))
            {
                _expirationMinutes = 60;
            }
        }

        public string GenerateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_expirationMinutes),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}