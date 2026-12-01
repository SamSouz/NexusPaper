using MySqlConnector;

namespace NexusPaper.Infrastructure.DAO;

internal static class DbValue
{
    internal static T Read<T>(MySqlDataReader reader, string name)
    {
        int i = reader.GetOrdinal(name);
        // Use the typed accessors rather than casting the driver's raw values.
        object value;
        if (typeof(T) == typeof(int)) value = reader.GetInt32(i);
        else if (typeof(T) == typeof(long)) value = reader.GetInt64(i);
        else if (typeof(T) == typeof(decimal)) value = reader.GetDecimal(i);
        else if (typeof(T) == typeof(bool)) value = reader.GetBoolean(i);
        else if (typeof(T) == typeof(DateTime)) value = reader.GetDateTime(i);
        else if (typeof(T) == typeof(string)) value = reader.GetString(i);
        else throw new NotSupportedException(typeof(T).Name);
        return (T)value;
    }

    internal static T? Optional<T>(MySqlDataReader reader, string name) where T : struct
    {
        int i = reader.GetOrdinal(name);
        return reader.IsDBNull(i) ? null : Read<T>(reader, name);
    }

    internal static string? OptionalString(MySqlDataReader reader, string name)
    {
        int i = reader.GetOrdinal(name);
        return reader.IsDBNull(i) ? null : reader.GetString(i);
    }
}
