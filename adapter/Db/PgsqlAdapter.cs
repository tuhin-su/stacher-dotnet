namespace Adapter.Db;

public class PgsqlAdapter : DbAdapter
{
    public override Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class
    {
        // MOCK IMPLEMENTATION
        return Task.FromResult<T?>(null);
    }
}
