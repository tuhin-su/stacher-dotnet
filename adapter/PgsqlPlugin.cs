using Core;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Adapter;

public class PgsqlPlugin : Plugin
{
    public override string Type => "db";
    public override string Name => "pgsql";

    private readonly string cs;

    public PgsqlPlugin()
    {
        var db = Config.Get("application").GetProperty("database");

        var host = db.GetProperty("host").GetString();
        var port = db.GetProperty("port").GetInt32();
        var name = db.GetProperty("name").GetString();
        var user = db.GetProperty("user").GetString();
        var pass = db.GetProperty("password").GetString();
        var ssl  = db.GetProperty("ssl").GetBoolean();

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(name))
            throw new FrameworkException("Invalid database configuration", 500);

        cs =
            $"Host={host};Port={port};Database={name};Username={user};Password={pass};" +
            $"SslMode={(ssl ? "Require" : "Disable")};Pooling=true;Maximum Pool Size=20";
    }

    // =========================================================
    // QUERY ONE
    // =========================================================
    public async Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class, new()
    {
        return await ExecuteSafe(async conn =>
        {
            await using var cmd = BuildCommand(conn, sql, args);
            await using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return Map<T>(reader);
        });
    }

    // =========================================================
    // QUERY MANY
    // =========================================================
    public async Task<List<T>> QueryMany<T>(string sql, params object[] args)
        where T : class, new()
    {
        return await ExecuteSafe(async conn =>
        {
            var list = new List<T>();

            await using var cmd = BuildCommand(conn, sql, args);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map<T>(reader));

            return list;
        });
    }

    // =========================================================
    // EXECUTE (NO RESULT)
    // =========================================================
    public async Task Execute(string sql, params object[] args)
    {
        await ExecuteSafe(async conn =>
        {
            await using var cmd = BuildCommand(conn, sql, args);
            await cmd.ExecuteNonQueryAsync();
            return 0;
        });
    }

    // =========================================================
    // EXECUTE SCALAR
    // =========================================================
    public async Task<T?> ExecuteScalar<T>(string sql, params object[] args)
    {
        return await ExecuteSafe(async conn =>
        {
            await using var cmd = BuildCommand(conn, sql, args);
            var result = await cmd.ExecuteScalarAsync();

            if (result == null || result is DBNull)
                return default;

            return (T)Convert.ChangeType(result, typeof(T));
        });
    }

    // =========================================================
    // SAFE EXECUTION WRAPPER
    // =========================================================
    private async Task<T> ExecuteSafe<T>(Func<NpgsqlConnection, Task<T>> fn)
    {
        try
        {
            await using var conn = new NpgsqlConnection(cs);
            await conn.OpenAsync();
            return await fn(conn);
        }
        catch (FrameworkException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FrameworkException("Database operation failed", 500, ex);
        }
    }

    // =========================================================
    // INTERNAL HELPERS
    // =========================================================

    private static NpgsqlCommand BuildCommand(
        NpgsqlConnection conn,
        string sql,
        object[] args)
    {
        var cmd = new NpgsqlCommand { Connection = conn };

        for (int i = 0; i < args.Length; i++)
        {
            var param = $"@p{i}";
            cmd.Parameters.AddWithValue(param, args[i]);
            sql = ReplaceFirst(sql, "?", param);
        }

        cmd.CommandText = sql;
        return cmd;
    }

    private static string ReplaceFirst(string text, string search, string replace)
    {
        var pos = text.IndexOf(search, StringComparison.Ordinal);
        if (pos < 0) return text;

        return text[..pos] + replace + text[(pos + search.Length)..];
    }

    private static T Map<T>(NpgsqlDataReader reader)
        where T : class, new()
    {
        var obj = new T();
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        for (int i = 0; i < reader.FieldCount; i++)
        {
            var col = reader.GetName(i);
            var prop = props.FirstOrDefault(
                p => p.Name.Equals(col, StringComparison.OrdinalIgnoreCase)
            );

            if (prop == null) continue;

            var val = reader.GetValue(i);
            if (val is DBNull) continue;

            prop.SetValue(obj, val);
        }

        return obj;
    }
}
