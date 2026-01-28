using Microsoft.AspNetCore.Http;

namespace Core;

public class Context
{
    public HttpContext Http { get; }
    public IQueryCollection Query => Http.Request.Query;

    public Context(HttpContext http)
    {
        Http = http;
    }

    public async Task<T?> Body<T>()
    {
        return await Http.Request.ReadFromJsonAsync<T>();
    }
}
