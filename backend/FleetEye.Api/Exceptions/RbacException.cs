namespace FleetEye.Api.Exceptions;

public class RbacException : Exception
{
    public RbacException() { }

    public RbacException(string message) : base(message) { }

    public RbacException(string message, Exception innerException) : base(message, innerException) { }
}
