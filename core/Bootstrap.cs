using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Core;

public static class Bootstrap
{
    public static void Init(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        // framework startup
        PluginAutoloader.Load();
        Router.Init();

        app.Run(async http =>
        {
            var response = await Router.Dispatch(http);

            http.Response.StatusCode = response.status;
            http.Response.ContentType = "application/json";
            await http.Response.WriteAsJsonAsync(response);
        });

        app.Run();
    }
}
