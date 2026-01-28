namespace Core;

public abstract class Plugin
{
    public abstract string Type { get; }   // db, cache, mq
    public abstract string Name { get; }   // pgsql, redis
}
