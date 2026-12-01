using MySqlConnector;

namespace NexusPaper.Infrastructure.Connection;

public sealed class MySqlConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(DatabaseSettings settings)
    {
        settings.Validate();
        var builder = new MySqlConnectionStringBuilder
        {
            Server = settings.Server,
            Port = settings.Port,
            Database = settings.Database,
            UserID = settings.User,
            Password = settings.Password,
            Pooling = true,
            ConnectionReset = true,
            ConnectionTimeout = 10,
            DefaultCommandTimeout = 30,
            DateTimeKind = MySqlDateTimeKind.Utc,
            SslMode = MySqlSslMode.Preferred,
            PersistSecurityInfo = false
        };
        _connectionString = builder.ConnectionString;
    }

    public async Task<MySqlConnection> AbrirAsync(CancellationToken ct = default)
    {
        var connection = new MySqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync(ct).ConfigureAwait(false);
            // DATETIME representa UTC por convencao; CURRENT_TIMESTAMP usa este fuso.
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "SET SESSION time_zone = '+00:00'";
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
