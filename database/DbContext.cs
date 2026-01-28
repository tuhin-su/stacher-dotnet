using Core;

namespace Database;

public class DbContext
{
    private readonly dynamic db;

    public DbContext()
    {
        db = PluginContext.Use("db", "pgsql");
    }

    // ============================
    // GENERIC READ
    // ============================

    public Task<List<T>> QueryMany<T>(string sql, params object[] args)
        where T : class, new()
    {
        return db.QueryMany<T>(sql, args);
    }

    public Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class, new()
    {
        return db.QueryOne<T>(sql, args);
    }

    // ============================
    // GENERIC WRITE
    // ============================

    public Task Execute(string sql, params object[] args)
    {
        return db.Execute(sql, args);
    }

    public Task<T?> ExecuteScalar<T>(string sql, params object[] args)
    {
        return db.ExecuteScalar<T>(sql, args);
    }
}
