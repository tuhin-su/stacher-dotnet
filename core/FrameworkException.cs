namespace Core;

public class FrameworkException : Exception
{
    public int Status { get; }

    public FrameworkException(string message, int status = 500)
        : base(message)
    {
        Status = status;
    }

    public FrameworkException(string message, int status, Exception inner)
        : base(message, inner)
    {
        Status = status;
    }
}
