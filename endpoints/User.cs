using Core;
using Database;
using Database.Models;

namespace Endpoints;

public class User : EndpointBase
{
    // ============================
    // GET /users
    // ============================
    [Endpoint("/users", Method = "GET")]
    public async Task<Response> list(Context ctx)
    {
        var db = new DbContext();

        var users = await db.QueryMany<Users>(
            "select * from users order by id"
        );

        return Response.Ok(users);
    }

    // ============================
    // GET /users/{id}
    // ============================
    [Endpoint("/users/{id}", Method = "GET")]
    public async Task<Response> get(Context ctx, int id)
    {
        var db = new DbContext();

        var user = await db.QueryOne<Users>(
            "select * from users where id = ?",
            id
        );

        if (user == null)
            return Response.Fail("User not found", 404);

        return Response.Ok(user);
    }

    // ============================
    // POST /users
    // ============================
    [Endpoint("/users", Method = "POST")]
    public async Task<Response> create(Context ctx)
    {
        var body = await ctx.Body<CreateUserRequest>();
        if (body == null)
            return Response.Fail("Invalid body", 400);

        var db = new DbContext();

        var id = await db.ExecuteScalar<int>(
            "insert into users(name) values (?) returning id",
            body.name
        );

        return Response.Ok(id, "User created");
    }

    public record CreateUserRequest(string name);
}
