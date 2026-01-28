using Core;
using Npgsql;
using System.Reflection;

namespace Adapter;

public class PgsqlPlugin : Plugin
{
    public override string Type => "db";
    public override string Name => "pgsql";

    private readonly string cs;

    public PgsqlPlugin()
    {
        var db = Core.Config.Get("application").GetProperty("database");

        cs =
            $"Host={db.GetProperty("host").GetString()};" +
            $"Port={db.GetProperty("port").GetInt32()};" +
            $"Database={db.GetProperty("name").GetString()};" +
            $"Username={db.GetProperty("user").GetString()};" +
            $"Password={db.GetProperty("password").GetString()};" +
            $"Pooling=true";
    }

    public async Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class, new()
    {
        await using var c = new NpgsqlConnection(cs);
        await c.OpenAsync();

        var cmd = new NpgsqlCommand(sql, c);
        for (int i = 0; i < args.Length; i++)
            cmd.Parameters.AddWithValue($"@p{i}", args[i]);

        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        var obj = new T();
        foreach (var p in typeof(T).GetProperties())
            if (r[p.Name] != DBNull.Value)
                p.SetValue(obj, r[p.Name]);

        return obj;
    }
}
