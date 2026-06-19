namespace FleetEye.Api.Exceptions;

public class AuditLogException : Exception
{
    public AuditLogException() { }

    public AuditLogException(string message) : base(message) { }

    public AuditLogException(string message, Exception innerException) : base(message, innerException) { }
}
