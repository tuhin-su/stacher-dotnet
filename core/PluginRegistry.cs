namespace Core;

public static class PluginRegistry
{
    private static readonly Dictionary<string, Dictionary<string, Plugin>> store = new();

    public static void Register(Plugin plugin)
    {
        if (!store.ContainsKey(plugin.Type))
            store[plugin.Type] = new Dictionary<string, Plugin>();

        store[plugin.Type][plugin.Name] = plugin;
    }

    public static Plugin Resolve(string type, string name)
    {
        if (store.TryGetValue(type, out var map) &&
            map.TryGetValue(name, out var plugin))
            return plugin;

        throw new Exception($"Plugin not found: {type}:{name}");
    }
}
