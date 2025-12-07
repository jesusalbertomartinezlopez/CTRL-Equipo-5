namespace Frutas.Domain.Errors
{
    // Clase genérica para representar el resultado de una operación (éxito o fallo)
    public class Result<T>
    {
        // Propiedad que almacena el valor en caso de éxito
        public T? Value { get; }
        
        // Propiedad que indica si la operación fue exitosa
        public bool IsSuccess { get; }
        
        // Propiedad que almacena los errores en caso de fallo
        public List<string> Errors { get; } = new List<string>();

        // Constructor privado para éxito
        private Result(T value)
        {
            IsSuccess = true;
            Value = value;
        }

        // Constructor privado para fallo
        private Result(List<string> errors)
        {
            IsSuccess = false;
            Errors = errors;
        }

        // Método estático para devolver un resultado exitoso
        public static Result<T> Success(T value) => new Result<T>(value);

        // Método estático para devolver un resultado fallido
        public static Result<T> Failure(List<string> errors) => new Result<T>(errors);
        
        // Sobrecarga para un solo error
        public static Result<T> Failure(string error) => new Result<T>(new List<string> { error });
    }
}