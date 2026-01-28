namespace Core;

public sealed class Response
{
    public int status { get; init; }
    public object? data { get; init; }
    public string msg { get; init; } = "";

    public static Response Ok(object? data = null, string msg = "Success")
        => new() { status = 200, data = data, msg = msg };

    public static Response Fail(string msg, int status = 400)
        => new() { status = status, data = null, msg = msg };
}
