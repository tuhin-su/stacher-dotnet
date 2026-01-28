using Core;

namespace Endpoints;

public class User : EndpointBase
{
    [Endpoint("/user/list", Method = "GET")]
    public Task<Response> list(Context ctx)
    {
        return Task.FromResult(Response.Ok(new[] { "user1", "user2" }));
    }

    [Endpoint("/user/create", Method = "POST")]
    public Task<Response> create(Context ctx)
    {
        return Task.FromResult(Response.Ok(null, "User created"));
    }
}
