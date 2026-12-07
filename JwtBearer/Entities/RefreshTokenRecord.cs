namespace JwtBearer.Entities
{
    public class RefreshTokenRecord
    {
        public Guid Jti { get; set; }
        public int UsuarioId { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public bool Revogado { get; set; }
    }
}
