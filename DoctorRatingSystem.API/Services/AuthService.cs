using DoctorRatingSystem.API.Exceptions;
using DoctorRatingSystem.Core.Entities;
using DoctorRatingSystem.Core.Interfaces;
using DoctorRatingSystem.Helpers;
namespace DoctorRatingSyste.Api.Services;

public class AuthService
{
    
 
    
     private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _config;

    public AuthService(IAuthRepository authRepository, IConfiguration config)
    {
        _authRepository = authRepository;
        _config = config;
    }
        
          public async Task<UserEntity> Register(string username, string password, string? branchCode = null)
        {
            if (await _authRepository.IsUserExist(username))
           throw AppException.BadRequest("Username already exists");

            var user = await _authRepository.Register(username, password, branchCode);
            if (user == null)
        {
                    throw AppException.Internal("Registration failed");
        }


            return user;
        }
        

}