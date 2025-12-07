using Frutas.Domain.Entities;
using System.Security.Claims;

namespace Frutas.Domain.Interfaces
{
    // Contrato para la creación y gestión de tokens
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
        // Opcional: ClaimsPrincipal GetPrincipalFromToken(string token);
    }
}