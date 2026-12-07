using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace JwtBearer.DTOs.InputModels
{
    public record class LoginRequest(string Email, string Senha)
    {
    }
}
