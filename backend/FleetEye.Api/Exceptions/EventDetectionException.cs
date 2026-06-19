namespace FleetEye.Api.Exceptions;

public class EventDetectionException : Exception
{
    public EventDetectionException() { }

    public EventDetectionException(string message) : base(message) { }

    public EventDetectionException(string message, Exception innerException) : base(message, innerException) { }
}
