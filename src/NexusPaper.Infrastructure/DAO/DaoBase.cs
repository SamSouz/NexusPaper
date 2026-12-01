using MySqlConnector;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal abstract class DaoBase(MySqlDataSession session)
{
    protected string LockClause(bool bloquear)
    {
        if (!bloquear) return string.Empty;
        if (!session.TemTransacao) throw new InvalidOperationException("FOR UPDATE exige transacao.");
        return " FOR UPDATE";
    }

    protected async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, Func<MySqlDataReader,T> map,
        CancellationToken ct, params (string Nome, object? Valor)[] parametros)
    {
        try
        {
            await using var cmd = session.CreateCommand(sql, false, parametros);
            await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
            var items = new List<T>();
            while (await reader.ReadAsync(ct).ConfigureAwait(false)) items.Add(map(reader));
            return items;
        }
        catch (MySqlException ex) { throw DbErrors.Translate(ex); }
    }

    protected async Task<T?> FindAsync<T>(string sql, Func<MySqlDataReader,T> map,
        CancellationToken ct, params (string Nome, object? Valor)[] parametros) where T : class
    {
        var items = await QueryAsync(sql, map, ct, parametros).ConfigureAwait(false);
        return items.SingleOrDefault();
    }

    protected async Task<T> ScalarAsync<T>(string sql, CancellationToken ct,
        params (string Nome, object? Valor)[] parametros)
    {
        try
        {
            await using var cmd = session.CreateCommand(sql, false, parametros);
            var value = await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false);
            if (value is null or DBNull) throw new InvalidOperationException("Consulta sem valor escalar.");
            return (T)Convert.ChangeType(value, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
        }
        catch (MySqlException ex) { throw DbErrors.Translate(ex); }
    }

    protected async Task<int> ExecuteAsync(string sql, CancellationToken ct,
        params (string Nome, object? Valor)[] parametros)
    {
        try
        {
            await using var cmd = session.CreateCommand(sql, true, parametros);
            return await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
        catch (MySqlException ex) { throw DbErrors.Translate(ex); }
    }

    protected async Task<int> InsertAsync(string sql, CancellationToken ct,
        params (string Nome, object? Valor)[] parametros)
    {
        try
        {
            await using var cmd = session.CreateCommand(sql, true, parametros);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            return checked((int)cmd.LastInsertedId);
        }
        catch (MySqlException ex) { throw DbErrors.Translate(ex); }
    }
}
