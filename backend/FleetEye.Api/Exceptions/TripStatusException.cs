namespace FleetEye.Api.Exceptions;

public class TripStatusException : Exception
{
    public TripStatusException() { }

    public TripStatusException(string message) : base(message) { }

    public TripStatusException(string message, Exception innerException) : base(message, innerException) { }
}
