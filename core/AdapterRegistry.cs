namespace Core;

public static class AdapterRegistry
{
    private static readonly Dictionary<string, Dictionary<string, Adapter>> store = new();

    public static void Register(Adapter adapter)
    {
        if (!store.ContainsKey(adapter.Type))
            store[adapter.Type] = new Dictionary<string, Adapter>();

        store[adapter.Type][adapter.Name] = adapter;
    }

    public static T Resolve<T>(string type, string name) where T : Adapter
    {
        if (store.TryGetValue(type, out var map) &&
            map.TryGetValue(name, out var adapter))
            return (T)adapter;

        throw new Exception($"Adapter not found: {type}:{name}");
    }
}
