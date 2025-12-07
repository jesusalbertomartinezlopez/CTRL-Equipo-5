namespace Frutas.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; } // Almacenamos el hash
        public required string Role { get; set; } // Rol para autorización
    }
}