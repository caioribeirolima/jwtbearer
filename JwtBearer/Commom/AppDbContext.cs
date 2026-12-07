using JwtBearer.Entities;
using Microsoft.EntityFrameworkCore;

namespace JwtBearer.Commom
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioRecord> Usuarios { get; set; }
        public DbSet<CargoRecord> Cargos { get; set; }
        public DbSet<RefreshTokenRecord> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefreshTokenRecord>(b =>
            {
                b.HasKey(rt => rt.Jti);
                b.HasIndex(rt => rt.UsuarioId);
            });
        }
    }
}
