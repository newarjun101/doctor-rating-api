using Microsoft.AspNetCore.Mvc;
using DoctorRatingSystem.Infrastructure.Database;

using DoctorRatingSystem.API.DTOs.request;
using DoctorRatingSystem.API.DTOs.BodyResponse;
using DoctorRatingSyste.Api.Services;
using DoctorRatingSystem.API.Exceptions;
using Microsoft.AspNetCore.Authorization;
namespace DoctorRatingSystem.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{

    private readonly AuthService _authService; 

public AuthController(AuthService authService)
{
    _authService = authService;
}

    [HttpPost("register")]
   [AllowAnonymous] 
public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
    
    if(request ==null)
        {
            throw AppException.BadRequest("Request body is null");
        }
    var user = await _authService.Register(request.Username, request.Password, request.BranchCode);

    return Ok(new BodyResponse<object>(
        success: true,
        message: "User registered successfully",
        data: new
        {
            user.Id,
            user.Username,
            user.BranchCode,
            user.CreatedAt,
            user.AccessToken,
            user.RefreshToken
        }
    ));
}

 


}