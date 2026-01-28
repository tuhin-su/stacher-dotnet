namespace Core;

public static class PluginContext
{
    public static Plugin Use(string type, string name)
    {
        return PluginRegistry.Resolve(type, name);
    }
}
