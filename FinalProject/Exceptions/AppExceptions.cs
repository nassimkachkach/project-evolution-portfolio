namespace FinalProject.Exceptions;

// The service layer throws these exceptions when a business rule fails.
// GlobalExceptionHandler turns each one into the correct HTTP status code,
// so the controllers do not need any if/else for errors.
// (In Milestones 03-04 there was only one ValidationException shown in the console.)

public abstract class AppException : Exception
{
    protected AppException(string message) : base(message)
    {
    }

    public abstract int StatusCode { get; }
    public abstract string Title { get; }
}

// 400 Bad Request - the input breaks a rule.
public class ValidationException : AppException
{
    public ValidationException(string field, string message) : base(message)
    {
        Errors = new Dictionary<string, string[]> { [field] = new[] { message } };
    }

    public Dictionary<string, string[]> Errors { get; }
    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "One or more validation errors occurred.";
}

// 401 Unauthorized - wrong username/password or not logged in.
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status401Unauthorized;
    public override string Title => "Unauthorized";
}

// 403 Forbidden - the item exists, but it belongs to another user.
public class ForbiddenException : AppException
{
    public ForbiddenException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status403Forbidden;
    public override string Title => "Forbidden";
}

// 404 Not Found - there is no item with this id.
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status404NotFound;
    public override string Title => "Not Found";
}

// 409 Conflict - for example the username is already taken.
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status409Conflict;
    public override string Title => "Conflict";
}
