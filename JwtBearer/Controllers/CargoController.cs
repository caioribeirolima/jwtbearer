using JwtBearer.Commom;
using JwtBearer.DTOs;
using JwtBearer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtBearer.Controllers
{

    [ApiController]
    public sealed class CargoController : ControllerBase
    {

        private readonly AppDbContext _db;
        public CargoController(AppDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("cargos")]
        public IActionResult GetCargos()
        {
            var cargos = _db.Cargos.ToList();
            return Ok(cargos);
        }

        [HttpPost("cargos")]
        public IActionResult CreateCargo([FromBody] CriarCargoRequest request)
        {
            var cargo = new CargoRecord(
                request.Id,
                request.Nome
            );

            _db.Cargos.Add(cargo);
            _db.SaveChanges();

            return CreatedAtAction(nameof(GetCargos), new { id = cargo.Id }, cargo);
        }
    }
}
