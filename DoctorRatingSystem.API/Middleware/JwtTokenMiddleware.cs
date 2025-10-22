using System.IdentityModel.Tokens.Jwt;
using System.Text;
using DoctorRatingSystem.API.Exceptions;
using DoctorRatingSystem.Core.Interfaces;
using Microsoft.IdentityModel.Tokens;


namespace DoctorRatingSystem.API.Middleware;


public class JwtTokenMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public JwtTokenMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task Invoke(HttpContext context, IAuthRepository authRepository)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (token != null)
            await AttachUserToContext(context, authRepository, token);

        await _next(context);
    }

    private async Task AttachUserToContext(HttpContext context, IAuthRepository authRepository, string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]??"-");

            // Validate the token
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            // Extract the user ID from token claims
            var userId = int.Parse(jwtToken.Claims.First(x => x.Type == "id").Value);

            // Attach user to HttpContext.Items for access in controllers

            context.Items["User"] = await authRepository.GetUserById(userId);
        }
        catch
        {

            throw new AppException("Invalid Token", 401);
            // If token validation fails, do nothing
            // User will not be attached, so secure routes will reject access
        }
    }



    // Extension method to add the middleware
   
}

public static class JwtMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<JwtTokenMiddleware>();
        }
    }