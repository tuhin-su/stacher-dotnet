using Adapter.Db;

namespace Core;

public static class AdapterResolver
{
    public static DbAdapter Db()
    {
        return new PgsqlAdapter();
    }
}
