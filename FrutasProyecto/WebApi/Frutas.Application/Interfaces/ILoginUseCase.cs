using Frutas.Application.Models.Requests;
using Frutas.Application.Models.Responses;
using Frutas.Domain.Errors; // Usaremos esta clase para el manejo de errores

namespace Frutas.Application.Interfaces
{
    // El caso de uso devuelve un token o una lista de errores
    public interface ILoginUseCase
    {
        Task<Result<AuthResponse>> ExecuteAsync(LoginRequest request);
    }
}