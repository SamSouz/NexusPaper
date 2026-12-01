namespace NexusPaper.Infrastructure.Connection;

public sealed class DatabaseSettings
{
    public required string Server { get; init; }
    public uint Port { get; init; } = 3306;
    public required string Database { get; init; }
    public required string User { get; init; }
    public required string Password { get; init; }

    public void Validate()
    {
        if (Server != "127.0.0.1" && !Server.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Nesta etapa, use uma conexao MySQL local.");
        if (Port is 0 or > 65535 || Database != "nexus_paper" ||
            string.IsNullOrWhiteSpace(User) || string.IsNullOrWhiteSpace(Password))
            throw new InvalidOperationException("Confira a configuracao local do MySQL.");
        if (User.Equals("root", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a conta MySQL dedicada ao Nexus Paper, nao root.");
    }
}
