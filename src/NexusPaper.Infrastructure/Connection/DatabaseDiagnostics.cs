using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Infrastructure.DAO;
using MySqlConnector;

namespace NexusPaper.Infrastructure.Connection;

public sealed class DatabaseDiagnostics(MySqlConnectionFactory factory) : IDatabaseDiagnostics
{
    public async Task<DiagnosticoBancoDto> ConsultarAsync(CancellationToken ct = default)
    {
        try
        {
            await using var conn = await factory.AbrirAsync(ct).ConfigureAwait(false);
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT DATABASE(), VERSION(), @@session.time_zone, " +
                "(SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE')";
            await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
            if (!await reader.ReadAsync(ct).ConfigureAwait(false))
                throw new InvalidOperationException("Diagnostico sem resultado.");
            return new(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetInt64(3));
        }
        catch (MySqlException ex) { throw DbErrors.Translate(ex); }
    }
}
