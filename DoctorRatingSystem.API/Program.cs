using DoctorRatingSystem.API.Middleware;
using DoctorRatingSystem.Core.Interfaces;
using DoctorRatingSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using DoctorRatingSystem.Infrastructure.Database;
using DoctorRatingSyste.Api.Services;

// 1️⃣ Create builder
var builder = WebApplication.CreateBuilder(args);

// 2️⃣ Register services BEFORE builder.Build()
builder.Services.AddControllers();

// Add configuration for injection
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Add DbContext (replace with your connection string)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add AuthService and repository
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();

// 3️⃣ Build the app
var app = builder.Build();

// 4️⃣ Configure middleware AFTER building
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseMiddleware<RequireBodyEmptyOrNullErrorMiddleware>();
app.UseJwtMiddleware();

// 5️⃣ Map controllers
app.MapControllers();

// 6️⃣ Run
app.Run();
