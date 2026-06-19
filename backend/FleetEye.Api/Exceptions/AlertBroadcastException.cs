namespace FleetEye.Api.Exceptions;

public class AlertBroadcastException : Exception
{
    public AlertBroadcastException() { }

    public AlertBroadcastException(string message) : base(message) { }

    public AlertBroadcastException(string message, Exception innerException) : base(message, innerException) { }
}
