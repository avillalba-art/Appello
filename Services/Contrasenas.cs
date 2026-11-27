using System.Security.Cryptography;

namespace Appello.Web.Services;

/// <summary>
/// Guarda y verifica contraseñas con PBKDF2 (SHA-256, sal aleatoria).
/// Formato guardado: iteraciones.sal.hash (Base64).
/// </summary>
public static class Contrasenas
{
    private const int Iteraciones = 600_000;
    private const int BytesSal = 16;
    private const int BytesHash = 32;

    public static string Crear(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(BytesSal);
        var hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, BytesHash);
        return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string? almacenado, string contrasena)
    {
        if (string.IsNullOrEmpty(almacenado)) return false;

        var partes = almacenado.Split('.');
        if (partes.Length != 3 || !int.TryParse(partes[0], out var iteraciones)) return false;

        try
        {
            var sal = Convert.FromBase64String(partes[1]);
            var esperado = Convert.FromBase64String(partes[2]);
            var calculado = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
