using JwtBearer.Entities;
using System.Security.Claims;

namespace JwtBearer.Commom
{
    public static class ClaimsHelper
    {
        public static ClaimsIdentity GerarClaims(UsuarioRecord usuario, CargoRecord cargo)
        {
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()));
            claims.AddClaim(new Claim(ClaimTypes.Email, usuario.Email));
            claims.AddClaim(new Claim(ClaimTypes.Role, cargo.Nome));
            return claims;
        }
    }
}
