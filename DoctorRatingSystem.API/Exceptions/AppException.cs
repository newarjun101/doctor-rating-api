namespace DoctorRatingSystem.API.Exceptions;

public class AppException : Exception
{

    public int StatusCode { get; set; }
    public AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;

    }

 

    public static AppException BadRequest(string message = "Bad Request") 
        => new AppException(message, 400);

    public static AppException Unauthorized(string message = "Unauthorized") 
        => new AppException(message, 401);

    public static AppException Forbidden(string message = "Forbidden") 
        => new AppException(message, 403);

    public static AppException NotFound(string message = "Not Found") 
        => new AppException(message, 404);

    public static AppException Conflict(string message = "Conflict") 
        => new AppException(message, 409);

    public static AppException UnprocessableEntity(string message = "Unprocessable Entity") 
        => new AppException(message, 422);

    public static AppException TooManyRequests(string message = "Too Many Requests") 
        => new AppException(message, 429);

    public static AppException Internal(string message = "Internal Server Error") 
        => new AppException(message, 500);
}