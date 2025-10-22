using System.Text.Json;

namespace DoctorRatingSystem.API.Middleware;

public class RequireBodyEmptyOrNullErrorMiddleware
{
    private readonly RequestDelegate _next;

    public RequireBodyEmptyOrNullErrorMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only check POST, PUT, PATCH
        if (context.Request.Method == HttpMethods.Post 
            || context.Request.Method == HttpMethods.Put 
            || context.Request.Method == HttpMethods.Patch)
        {
            context.Request.EnableBuffering(); // allow reread of body
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (string.IsNullOrWhiteSpace(body))
            {
                context.Response.StatusCode = 400; // Bad Request
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    success = false,
                    message = "Request body cannot be empty",
                    data = (object?)null,
                    error = new { errorMessage = "Empty request body", statusCode = 400 }
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                return;
            }
        }

        await _next(context);
    }
}
