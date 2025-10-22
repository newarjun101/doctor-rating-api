using DoctorRatingSystem.Core.Entities;

namespace DoctorRatingSystem.Core.Interfaces;

public interface IAuthRepository
{
    Task<bool> IsUserExist(string username);
    Task<UserEntity?> Register(string username, string password, string? branchCode);
    Task<UserEntity?> Login(string username, string password);

    Task<UserEntity?> GetUserById(int id);
}