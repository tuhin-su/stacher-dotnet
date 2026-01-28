namespace Core;

public static class PluginAutoloader
{
    public static void Load()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in asm.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface)
                    continue;

                if (!typeof(Plugin).IsAssignableFrom(type))
                    continue;

                var instance = (Plugin)Activator.CreateInstance(type)!;
                PluginRegistry.Register(instance);

                Console.WriteLine($"Loaded plugin: {instance.Type}:{instance.Name}");
            }
        }
    }
}
