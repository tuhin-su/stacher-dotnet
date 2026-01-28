using Core;
using Database;
using Database.Models;

namespace Endpoints;

public class User : EndpointBase
{
    [Endpoint("/users", Method = "GET")]
    public async Task<Response> list(Context ctx)
    {
        var db = new DbContext();
        var users = await db.Users();

        return Response.Ok(users);
    }

    [Endpoint("/users/{id}", Method = "GET")]
    public async Task<Response> get(Context ctx, int id)
    {
        dynamic db = db = PluginContext.Use("db", "pgsql");;
        var user = await db.QueryOne<dynamic>(
            "select * from users where id = ?",
            id
        );

        if (user == null)
            return Response.Fail("User not found",404);
        return Response.Ok(user);
    }

    [Endpoint("/users", Method = "POST")]
    public async Task<Response> create(Context ctx)
    {
        var db = new DbContext();
        await db.InsertUser("New User");

        return Response.Ok();
    }
}
