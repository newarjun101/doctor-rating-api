
namespace DoctorRatingSystem.Infrastructure.Database;

using DoctorRatingSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserEntity> UserEntity { get; set; } = null!;// Add User table
}