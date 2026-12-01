using System.Data;
using MySqlConnector;
using NexusPaper.Application.Interfaces;
using NexusPaper.Infrastructure.Connection;
using NexusPaper.Infrastructure.DAO;

namespace NexusPaper.Infrastructure.Transactions;

public sealed class MySqlDataSessionFactory(MySqlConnectionFactory factory) : IDataSessionFactory
{
    public async Task<IDataSession> AbrirAsync(bool transacional = false, CancellationToken ct = default)
    {
        MySqlConnection? connection = null;
        try
        {
            connection = await factory.AbrirAsync(ct).ConfigureAwait(false);
            var transaction = transacional
                ? await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct).ConfigureAwait(false)
                : null;
            return new MySqlDataSession(connection, transaction);
        }
        catch (MySqlException ex)
        {
            if (connection is not null) await connection.DisposeAsync().ConfigureAwait(false);
            throw DbErrors.Translate(ex);
        }
        catch
        {
            if (connection is not null) await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
