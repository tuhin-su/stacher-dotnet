using System.Reflection;

namespace Core;

public static class Router
{
    private static Dictionary<(string, string), Func<Context, Task<Response>>> routes = new();

    public static void Init()
    {
        var types = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(EndpointBase)));

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);

            foreach (var method in type.GetMethods())
            {
                var attr = method.GetCustomAttribute<EndpointAttribute>();
                if (attr == null) continue;

                var key = (attr.Route, attr.Method.ToUpper());

                if (routes.ContainsKey(key))
                    throw new Exception($"Duplicate endpoint: {attr.Route}");

                routes[key] = ctx =>
                    (Task<Response>)method.Invoke(instance!, new object[] { ctx })!;
            }
        }
    }

    public static Func<Context, Task<Response>>? Resolve(string path, string method)
    {
        routes.TryGetValue((path, method.ToUpper()), out var fn);
        return fn;
    }
}
