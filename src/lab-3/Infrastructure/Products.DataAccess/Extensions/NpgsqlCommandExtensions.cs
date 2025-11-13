using Microsoft.IdentityModel.Tokens;
using Npgsql;
using NpgsqlTypes;

namespace Products.DataAccess.Extensions;

public static class NpgsqlCommandExtensions
{
    public static void AddParameter(
        this NpgsqlCommand command,
        string name,
        object? value,
        NpgsqlDbType? dbType = null,
        string? dataTypeName = null)
    {
        NpgsqlParameter parameter = command.Parameters.Add(
            new NpgsqlParameter(name, value is null ? DBNull.Value : value));

        if (dbType is not null)
            parameter.NpgsqlDbType = dbType.Value;

        if (!dataTypeName.IsNullOrEmpty())
            parameter.DataTypeName = dataTypeName;
    }

    public static void AddParameters(
        this NpgsqlCommand command,
        IEnumerable<KeyValuePair<string, object?>> parameters)
    {
        foreach (KeyValuePair<string, object?> p in parameters)
            command.Parameters.Add(new NpgsqlParameter(p.Key, p.Value));
    }
}
