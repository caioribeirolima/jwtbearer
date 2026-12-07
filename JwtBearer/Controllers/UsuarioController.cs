using JwtBearer.Commom;
using JwtBearer.DTOs;
using JwtBearer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtBearer.Controllers
{

    [ApiController]
    public sealed class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _db;
        public UsuarioController(AppDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("usuarios")]
        public IActionResult GetUsuarios()
        {
            var usuarios = _db.Usuarios.ToList();
            return Ok(usuarios);
        }


        [AllowAnonymous]
        [HttpPost("usuarios")]
        public IActionResult CreateUsuario([FromBody] CriarUsuarioRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest("Email e senha são obrigatórios.");

            if (_db.Usuarios.Any(u => u.Email == request.Email))
                return Conflict("Já existe um usuário com este e-mail.");

            if (!_db.Cargos.Any(c => c.Id == request.CargoId))
                return BadRequest("Cargo informado não existe.");

            var usuario = new UsuarioRecord(
                request.Id,
                request.Nome,
                request.Email,
                PasswordHasher.Hash(request.Senha),
                request.CargoId
            );

            _db.Usuarios.Add(usuario);
            _db.SaveChanges();

            return CreatedAtAction(nameof(GetUsuarios), new { id = usuario.Id }, usuario);
        }
    }
}
