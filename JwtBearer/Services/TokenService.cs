using JwtBearer.Entities;
using JwtBearer.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using JwtBearer.Commom;
using System.Security.Claims;
using System.Text;

namespace JwtBearer.Services
{
    public sealed class TokenService : ITokenService
    {

        private readonly IConfiguration _configuration;
        private readonly JwtSecurityTokenHandler _handler;

        public TokenService(IConfiguration configuration, JwtSecurityTokenHandler handler)
        {
            _configuration = configuration;
            _handler = handler;
        }

        public RefreshTokenResult GerarRefreshToken(UsuarioRecord usuario)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"] ?? "");
            var credencials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var jti = Guid.NewGuid();
            var expiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpirationTimeInMinutesRefreshToken"] ?? "0"));

            var subject = new ClaimsIdentity();
            subject.AddClaim(new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()));
            subject.AddClaim(new Claim(JwtRegisteredClaimNames.Jti, jti.ToString()));
            subject.AddClaim(new Claim(TokenTypes.TypClaim, TokenTypes.Refresh));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                Subject = subject,
                SigningCredentials = credencials,
                Expires = expiresAt,
            };

            var token = _handler.CreateToken(tokenDescriptor);
            var stringToken = _handler.WriteToken(token);

            return new RefreshTokenResult(stringToken, jti, expiresAt);
        }

        public string GerarToken(UsuarioRecord usuario, CargoRecord cargo)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"] ?? "");
            var credencials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var subject = ClaimsHelper.GerarClaims(usuario, cargo);
            subject.AddClaim(new Claim(TokenTypes.TypClaim, TokenTypes.Access));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                Subject = subject,
                SigningCredentials = credencials,
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpirationTimeInMinutesToken"] ?? "0")),
            };

            var token = _handler.CreateToken(tokenDescriptor);
            var stringToken = _handler.WriteToken(token);

            return stringToken;
        }

        public TokenValidationOutcome ValidarToken(string token)
        {
            var tokenValidationParameters = TokenHelpers.GetTokenValidationParameters(_configuration);
            try
            {
                var principal = _handler.ValidateToken(token, tokenValidationParameters, out _);

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
                var jtiClaim = principal.FindFirst(JwtRegisteredClaimNames.Jti);
                var typClaim = principal.FindFirst(TokenTypes.TypClaim);

                if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                    return TokenValidationOutcome.Invalid();

                Guid? jti = null;
                if (jtiClaim is not null && Guid.TryParse(jtiClaim.Value, out var parsedJti))
                    jti = parsedJti;

                return new TokenValidationOutcome(true, userId, jti, typClaim?.Value);
            }
            catch (SecurityTokenException)
            {
                return TokenValidationOutcome.Invalid();
            }
        }
    }
}
