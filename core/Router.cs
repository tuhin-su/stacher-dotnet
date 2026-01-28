using System.Reflection;

namespace Core;

public static class Router
{
    private static readonly Dictionary<string, Func<Context, Task<Response>>> routes = new();

    public static void Init()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in asm.GetTypes())
            {
                if (!typeof(EndpointBase).IsAssignableFrom(type))
                    continue;

                if (type.IsAbstract)
                    continue;

                var instance = Activator.CreateInstance(type);

                foreach (var method in type.GetMethods())
                {
                    var attr = method.GetCustomAttribute<EndpointAttribute>();
                    if (attr == null) continue;

                    var key = $"{attr.Method}:{attr.Route}";

                    routes[key] = ctx =>
                        (Task<Response>)method.Invoke(instance, new object[] { ctx })!;
                }
            }
        }
    }

    public static async Task<Response> Dispatch(HttpContext http)
    {
        var key = $"{http.Request.Method}:{http.Request.Path}";
        var ctx = new Context(http);

        if (!routes.TryGetValue(key, out var handler))
            return Response.Fail("Not Found", 404);

        try
        {
            return await handler(ctx);
        }
        catch (FrameworkException fx)
        {
            return Response.Fail(fx.Message, fx.Status);
        }
        catch (Exception)
        {
            // fallback – never leak internals
            return Response.Fail("Internal server error", 500);
        }
    }

}
