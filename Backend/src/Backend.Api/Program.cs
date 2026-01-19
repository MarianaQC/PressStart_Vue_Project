using Backend.Application.Auth.Login;
using Backend.Application.Auth.Register;
using Backend.Application.Users;
using Backend.Infrastructure.Persistence;
using Backend.Infrastructure.Users;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<RegisterHandler>();

// Controllers
builder.Services.AddControllers();

// CORS para Vue (Vite: 5173)
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("VueDev", p =>
        p.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// EF Core (SQL Server)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));


// DI: repos + use cases
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<RegisterHandler>();

var app = builder.Build();

// Pipeline
app.UseCors("VueDev");

app.MapControllers();

app.Run();