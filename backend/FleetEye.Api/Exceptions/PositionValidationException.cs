namespace FleetEye.Api.Exceptions;

public class PositionValidationException : Exception
{
    public PositionValidationException() { }

    public PositionValidationException(string message) : base(message) { }

    public PositionValidationException(string message, Exception innerException) : base(message, innerException) { }
}
