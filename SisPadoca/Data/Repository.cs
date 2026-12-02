using System.Data;
using Microsoft.Data.Sqlite;

namespace SisPadoca.Data;

public static class Repository
{
    public static DataTable Query(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        return command.ExecuteNonQuery();
    }

    public static long Insert(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        command.ExecuteNonQuery();

        using var identityCommand = connection.CreateCommand();
        identityCommand.CommandText = "SELECT last_insert_rowid();";
        return Convert.ToInt64(identityCommand.ExecuteScalar());
    }

    private static void AddParameters(
        SqliteCommand command,
        (string Name, object? Value)[] parameters)
    {
        foreach (var parameter in parameters)
        {
            command.Parameters.AddWithValue(
                parameter.Name,
                parameter.Value ?? DBNull.Value);
        }
    }
}
