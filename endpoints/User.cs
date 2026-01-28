using Core;
using Database.Models;

namespace Endpoints;

public class User : EndpointBase
{
    [Endpoint("/users", Method = "GET")]
    public async Task<Response> list(Context ctx)
    {
        dynamic db = PluginContext.Use("db", "pgsql");

        var users = await db.QueryMany<Database.Models.User>(
            "select * from users"
        );

        return Response.Ok(users);
    }
}
