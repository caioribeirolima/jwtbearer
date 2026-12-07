using JwtBearer.Commom;
using JwtBearer.DTOs.InputModels;
using JwtBearer.DTOs.ViewModels;
using JwtBearer.Entities;
using JwtBearer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtBearer.Controllers
{

    [ApiController]
    public sealed class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _db;

        public AuthController(ITokenService tokenService, AppDbContext db)
        {
            _tokenService = tokenService;
            _db = db;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest();

            var usuario = _db.Usuarios.SingleOrDefault(u => u.Email == request.Email);

            if (usuario is null)
                return Unauthorized();

            if (!PasswordHasher.Verify(request.Senha, usuario.Senha))
                return Unauthorized();

            var cargo = _db.Cargos.SingleOrDefault(c => c.Id == usuario.CargoId);

            if (cargo is null)
                return Unauthorized();

            var token = _tokenService.GerarToken(usuario, cargo);
            var refresh = _tokenService.GerarRefreshToken(usuario);

            _db.RefreshTokens.Add(new RefreshTokenRecord
            {
                Jti = refresh.Jti,
                UsuarioId = usuario.Id,
                ExpiresAtUtc = refresh.ExpiresAtUtc,
                Revogado = false
            });
            await _db.SaveChangesAsync();

            return Ok(new LoginResponse(token, refresh.Token));
        }



        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest();

            var validation = _tokenService.ValidarToken(request.RefreshToken);

            if (!validation.IsValid
                || validation.Typ != TokenTypes.Refresh
                || validation.UserId is null
                || validation.Jti is null)
                return Unauthorized();

            var stored = _db.RefreshTokens.SingleOrDefault(rt => rt.Jti == validation.Jti.Value);

            if (stored is null || stored.Revogado || stored.ExpiresAtUtc <= DateTime.UtcNow)
                return Unauthorized();

            var usuario = _db.Usuarios.SingleOrDefault(u => u.Id == validation.UserId.Value);

            if (usuario is null)
                return Unauthorized();

            var cargo = _db.Cargos.SingleOrDefault(c => c.Id == usuario.CargoId);

            if (cargo is null)
                return Unauthorized();

            stored.Revogado = true;

            var token = _tokenService.GerarToken(usuario, cargo);
            var refresh = _tokenService.GerarRefreshToken(usuario);

            _db.RefreshTokens.Add(new RefreshTokenRecord
            {
                Jti = refresh.Jti,
                UsuarioId = usuario.Id,
                ExpiresAtUtc = refresh.ExpiresAtUtc,
                Revogado = false
            });
            await _db.SaveChangesAsync();

            return Ok(new LoginResponse(token, refresh.Token));
        }
    }
}
