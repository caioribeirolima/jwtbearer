namespace JwtBearer.Entities
{
    public record class UsuarioRecord(int Id, string Nome, string Email, string Senha, int CargoId)
    {
    }
}