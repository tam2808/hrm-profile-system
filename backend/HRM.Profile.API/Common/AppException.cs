namespace HRM.Profile.API.Common;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string MsgCode { get; }
    public object? Errors { get; }

    protected AppException(int statusCode, string msgCode, string message, object? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        MsgCode = msgCode;
        Errors = errors;
    }
}

public class ValidationException : AppException
{
    public ValidationException(string msgCode, string message, object? errors = null)
        : base(StatusCodes.Status400BadRequest, msgCode, message, errors)
    {
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string msgCode, string message)
        : base(StatusCodes.Status404NotFound, msgCode, message)
    {
    }
}

public class ConflictException : AppException
{
    public ConflictException(string message, string msgCode = "ERR_CONFLICT")
        : base(StatusCodes.Status409Conflict, msgCode, message)
    {
    }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message, string msgCode = "ERR_UNAUTHORIZED")
        : base(StatusCodes.Status401Unauthorized, msgCode, message)
    {
    }
}
