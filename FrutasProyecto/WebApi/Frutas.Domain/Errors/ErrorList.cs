namespace Frutas.Domain.Errors
{
    // Clase de utilidad para generar listas de errores estándar
    public static class ErrorList
    {
        // Devuelve un resultado fallido con el código 404
        public static Result<T> NotFound<T>(string message = "Recurso no encontrado.")
        {
            // Podrías usar un DTO de error más complejo, pero por ahora es suficiente
            return Result<T>.Failure(message);
        }

        // Devuelve un resultado fallido con el código 401
        public static Result<T> Unauthorized<T>(string message = "Acceso no autorizado.")
        {
            return Result<T>.Failure(message);
        }
        
        // Opcional: Para el LoginUseCase, ya que no es genérico
        public static List<string> NotFound(string message = "Recurso no encontrado.")
        {
            return new List<string> { message };
        }
        
        public static List<string> Unauthorized(string message = "Acceso no autorizado.")
        {
            return new List<string> { message };
        }
    }
}