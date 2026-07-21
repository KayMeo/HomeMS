using Microsoft.EntityFrameworkCore;
using HomeMS.Infrastructure.Data;
using HomeMS.Application.Interfaces;
using HomeMS.Infrastructure.Services;
using Scalar.AspNetCore;
using HomeMS.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Register AppDbContext with PostgreSQL connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<IAppDbContext, AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddControllers();

builder.Services.AddScoped<IPropertyReviewService, PropertyReviewService>();

builder.Services.AddScoped<IChatService, ChatService>();

// 1. Add OpenAPI generation services (.NET 10 requirement)
builder.Services.AddOpenApi(); 

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

// --- AUTOMATIC DATABASE MIGRATION ENGINE ---
// This handles creating your tables in Docker automatically on startup!
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.EnsureCreatedAsync(); 
        Console.WriteLine("--> Database initialization successful! All tables verified.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Critical Database Sync Error: {ex.Message}");
    }
}
// --------------------------------------------

// 2. Map the documentation endpoints when developing locally
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();         
    app.MapScalarApiReference(); 
}

app.UseAuthorization();
app.MapControllers();
app.Run();