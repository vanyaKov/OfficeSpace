namespace OfficeSpace.Application.Common.Exceptions;

public class AppException : Exception
{
    public int StatusCode { get; }
    public string? ErrorCode { get; }

    public AppException(string message, int statusCode = 400, string? errorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, 404, "not_found") { }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, 409, "conflict") { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Access denied.")
        : base(message, 403, "forbidden") { }
}

public class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message = "Unauthorized.")
        : base(message, 401, "unauthorized") { }
}
