namespace AstroPlanner.Application.Exceptions;

public class InvalidSessionException : Exception
{
    public InvalidSessionException() { }

    public InvalidSessionException(string message) : base(message) { }

    public InvalidSessionException(string message, Exception innerException)
        : base(message, innerException) { }
}
