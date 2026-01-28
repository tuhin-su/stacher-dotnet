using Core;

var builder = WebApplication.CreateBuilder(args);

var server = Config.Get("application").GetProperty("server");
var host = server.GetProperty("host").GetString();
var port = server.GetProperty("port").GetInt32();

builder.WebHost.UseUrls($"http://{host}:{port}");

var app = builder.Build();

Bootstrap.Init();

app.Run(async ctx =>
{
    var res = await Router.Dispatch(ctx);
    ctx.Response.ContentType = "application/json";
    await ctx.Response.WriteAsJsonAsync(res);
});

app.Run();
