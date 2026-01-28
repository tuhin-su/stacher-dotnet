using Core;
using Database;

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
}
