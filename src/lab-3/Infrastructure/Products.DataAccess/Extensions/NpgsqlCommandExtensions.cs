using Npgsql;

namespace Products.DataAccess.Extensions;

public static class NpgsqlCommandExtensions
{
    public static void AddParameter(
        this NpgsqlCommand command, string name, object? value)
    {
        command.Parameters.Add(new NpgsqlParameter(name, value ?? DBNull.Value));
    }

    public static void AddParameters(
        this NpgsqlCommand command,
        IEnumerable<KeyValuePair<string, object?>> parameters)
    {
        foreach (KeyValuePair<string, object?> p in parameters)
            command.Parameters.Add(new NpgsqlParameter(p.Key, p.Value ?? DBNull.Value));
    }
}
