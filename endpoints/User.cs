using Core;

namespace Endpoints;

public class User : EndpointBase
{
    [Endpoint("/users", Method = "GET")]
    public async Task<Response> list(Context ctx)
    {
        var db = PluginContext.Use("db", "pgsql");
        dynamic pg = db;
        var users = await pg.QueryMany<User>("select * from users");
        return Response.Ok(users);
    }
}
