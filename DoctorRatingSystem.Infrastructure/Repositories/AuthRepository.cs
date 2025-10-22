namespace DoctorRatingSystem.Infrastructure.Repositories;

using DoctorRatingSystem.Infrastructure.Database;
using DoctorRatingSystem.Core.Interfaces;
using DoctorRatingSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<bool> IsUserExist(string username)
    {
        return await _context.Set<UserEntity>().AnyAsync(u => u.Username == username);
    }

    public async Task<UserEntity?> Register(string username, string password, string? branchCode = null)
    {
        var user = new UserEntity
        {
            Username = username,
            PasswordHash = password, // TODO: hash this before storing in production
            BranchCode = branchCode,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Set<UserEntity>().AddAsync(user);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task<UserEntity?> Login(string username, string password)
    {
        var user = await _context.Set<UserEntity>().FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return null;

        // Plain-text check for now. Replace with hashed verification in production.
        if (user.PasswordHash != password) return null;

        return user;
    }

    public async Task<UserEntity?> GetUserById(int id)
    {
        return await _context.Set<UserEntity>().FirstOrDefaultAsync(u => u.Id == id);
    }
}
