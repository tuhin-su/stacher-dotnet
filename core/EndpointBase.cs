namespace Core;

public abstract class EndpointBase
{
    protected readonly dynamic db;

    protected EndpointBase()
    {
        db = AdapterResolver.Db();
    }
}
