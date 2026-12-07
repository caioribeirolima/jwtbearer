namespace JwtBearer.DTOs
{
    public record class CriarUsuarioRequest(int Id, string Nome, string Email, string Senha, int CargoId)
    {
    }
}