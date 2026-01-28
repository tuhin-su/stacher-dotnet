namespace Adapter.Db;

public abstract class DbAdapter
{
    public abstract Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class;
}
