namespace Core;

public static class AdapterContext
{
    public static T Use<T>(string type, string name) where T : Adapter
    {
        return AdapterRegistry.Resolve<T>(type, name);
    }
}
