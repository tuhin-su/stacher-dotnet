namespace Core;

public abstract class Adapter
{
    // adapter category: "db", "cache", "mq", etc.
    public abstract string Type { get; }

    // adapter name: "pgsql", "mysql", "redis"
    public abstract string Name { get; }
}
