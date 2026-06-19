namespace FleetEye.Api.Exceptions;

public class ReportException : Exception
{
    public ReportException() { }

    public ReportException(string message) : base(message) { }

    public ReportException(string message, Exception innerException) : base(message, innerException) { }
}
