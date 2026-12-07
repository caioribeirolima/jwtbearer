namespace JwtBearer.DTOs.ViewModels
{
    public record class LoginResponse(string token, string refreshToken)
    {
    }
}
