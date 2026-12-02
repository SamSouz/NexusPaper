using System.Net.Mail;

namespace NexusPaper.Application.Validators;

public static class EmailValidator
{
    public static string Normalizar(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();
    public static bool Valido(string? email)
    {
        string valor = Normalizar(email);
        return valor.Length is > 0 and <= 254 && MailAddress.TryCreate(valor, out var endereco)
            && string.Equals(endereco.Address, valor, StringComparison.Ordinal);
    }
}
