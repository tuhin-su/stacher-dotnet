using Core;
using Database.Models;

namespace Endpoints;

public class Auth : EndpointBase
{
    [Endpoint("/login", Method = "POST")]
    public async Task<Response> login(Context ctx)
    {
        var user = await db.QueryOne<User>("select * from users where email=?", "test@test.com");

        if (user == null)
            return Response.Fail("Invalid credentials");

        return Response.Ok(user, "Login success");
    }
}
