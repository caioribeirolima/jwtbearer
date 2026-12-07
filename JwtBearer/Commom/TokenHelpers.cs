using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace JwtBearer.Commom
{
    public static class TokenHelpers
    {
        public static TokenValidationParameters GetTokenValidationParameters(IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var tokenKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"] ?? string.Empty);
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(tokenKey),
                ClockSkew = TimeSpan.Zero
            };
        }
    }
}
