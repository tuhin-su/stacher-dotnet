namespace Core;

public static class AdapterAutoloader
{
    public static void Load()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in asm.GetTypes())
            {
                if (type.IsAbstract)
                    continue;

                if (!typeof(Adapter).IsAssignableFrom(type))
                    continue;

                var instance = (Adapter)Activator.CreateInstance(type)!;
                AdapterRegistry.Register(instance);
            }
        }
    }
}
