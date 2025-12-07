namespace Frutas.Application.Models.Requests
{
    // Uso de record para DTOs (Buenas Prácticas Generales)
    public record LoginRequest(string Username, string Password);
}