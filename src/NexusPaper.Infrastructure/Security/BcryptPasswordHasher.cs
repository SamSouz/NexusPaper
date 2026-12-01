using System.Text;
using NexusPaper.Application.Interfaces;
using BCryptLib = BCrypt.Net.BCrypt;

namespace NexusPaper.Infrastructure.Security;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public string GerarHash(string senha)
    {
        ArgumentNullException.ThrowIfNull(senha);
        if (senha.EnumerateRunes().Count() < 12 || Encoding.UTF8.GetByteCount(senha) > 72)
            throw new ArgumentException("A senha deve ter pelo menos 12 caracteres e no maximo 72 bytes UTF-8.", nameof(senha));
        return BCryptLib.HashPassword(senha, workFactor: 12);
    }

    public bool Verificar(string senha, string hash)
    {
        if (string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(hash) || hash.Length != 60 || Encoding.UTF8.GetByteCount(senha) > 72)
            return false;
        try { return BCryptLib.Verify(senha, hash); }
        catch (BCrypt.Net.SaltParseException) { return false; }
        catch (ArgumentException) { return false; }
        catch (FormatException) { return false; }
    }
}
