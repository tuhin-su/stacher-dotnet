namespace Core;

[AttributeUsage(AttributeTargets.Method)]
public sealed class EndpointAttribute : Attribute
{
    public string Route { get; }
    public string Method { get; init; } = "POST";

    public EndpointAttribute(string route)
    {
        Route = route;
    }
}
