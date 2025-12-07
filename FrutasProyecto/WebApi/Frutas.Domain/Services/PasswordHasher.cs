using System.Security.Cryptography;
using System.Text;

namespace Frutas.Domain.Services
{
    // Clase simple para demostrar el hashing de contraseñas
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            using (var sha256 = SHA256.Create())
            {
                // Convertir la contraseña a bytes
                var bytes = Encoding.UTF8.GetBytes(password);
                
                // Calcular el hash
                var hashBytes = sha256.ComputeHash(bytes);
                
                // Convertir el hash de vuelta a string (formato hexadecimal)
                return Convert.ToHexString(hashBytes);
            }
        }
        
        // Función para verificar una contraseña contra un hash
        public static bool VerifyPassword(string password, string storedHash)
        {
            var newHash = HashPassword(password);
            return newHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static bool VerifyPassword(string password, object passwordHash)
        {
            if (passwordHash == null) return false;
            var stored = passwordHash as string ?? passwordHash.ToString();
            return VerifyPassword(password, stored);
        }
    }
}