using Microsoft.AspNetCore.Identity;

namespace EjercicioEY.Servicios
{
    public class SecurityHelper
    {
        private static PasswordHasher<string> _hasher = new PasswordHasher<string>();

        public static string Encriptar(string password) => _hasher.HashPassword("user", password);

        public static bool Verificar(string hashed, string provided) =>
            _hasher.VerifyHashedPassword("user", hashed, provided) != PasswordVerificationResult.Failed;
    }
}
