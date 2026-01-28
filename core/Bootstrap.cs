using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Core;

public static class Bootstrap
{
    public static void Run(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        AdapterAutoloader.Load();
        Router.Init();

        app.Run(async context =>
        {
            var path = context.Request.Path.Value!;
            var method = context.Request.Method;

            var handler = Router.Resolve(path, method);

            if (handler == null)
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsJsonAsync(Response.Fail("Endpoint not found", 404));
                return;
            }

            var ctx = new Context(context);
            var result = await handler(ctx);

            context.Response.StatusCode = result.status;
            await context.Response.WriteAsJsonAsync(result);
        });

        app.Run();
    }
}
