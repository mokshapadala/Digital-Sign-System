using System.Security.Cryptography;

namespace DigitalSign.API.Helpers
{
    public static class HashHelper
    {
        public static string GenerateFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hash = sha256.ComputeHash(stream);
            return Convert.ToBase64String(hash);
        }
    }
}
