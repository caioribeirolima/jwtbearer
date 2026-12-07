using JwtBearer.Entities;

namespace JwtBearer.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(UsuarioRecord usuario, CargoRecord cargo);
        RefreshTokenResult GerarRefreshToken(UsuarioRecord usuario);
        TokenValidationOutcome ValidarToken(string token);
    }

    public record RefreshTokenResult(string Token, Guid Jti, DateTime ExpiresAtUtc);

    public record TokenValidationOutcome(bool IsValid, int? UserId, Guid? Jti, string? Typ)
    {
        public static TokenValidationOutcome Invalid() => new(false, null, null, null);
    }
}
