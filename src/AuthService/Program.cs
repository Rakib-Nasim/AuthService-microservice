using AuthService.Application;
using AuthService.Filters;
using AuthService.Infrastructure;
using AuthService.Infrastructure.Persistence;
using AuthService.Middleware;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// --- Redis ---
// Try to connect to Redis; if unavailable, register null so TokenService falls back to in-memory store.
try
{
    var redisConnectionString = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
    var redis = ConnectionMultiplexer.Connect(redisConnectionString);
    builder.Services.AddSingleton<IConnectionMultiplexer>(redis);
    Console.WriteLine("Connected to Redis.");
}
catch (Exception ex)
{
    Console.WriteLine($"Redis is not available. Using in-memory fallback for refresh tokens. Error: {ex.Message}");
    builder.Services.AddSingleton<IConnectionMultiplexer>(sp => (IConnectionMultiplexer)null!);
}

// --- Clean Architecture Layers ---
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// --- Swagger ---
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

var app = builder.Build();

// --- Initialize / Seed Database ---
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
        Console.WriteLine("Auth Database successfully migrated and seeded.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding the Auth Database: {ex.Message}");
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

try
{
    app.MapControllers();
}
catch (System.Reflection.ReflectionTypeLoadException ex)
{
    var errorLines = new System.Collections.Generic.List<string> { "=== ReflectionTypeLoadException Loader Exceptions ===" };
    if (ex.LoaderExceptions != null)
    {
        foreach (var loaderEx in ex.LoaderExceptions)
        {
            errorLines.Add($"Loader Exception: {loaderEx?.Message}");
        }
    }
    try
    {
        System.IO.File.WriteAllLines("loader_errors.txt", errorLines);
    }
    catch { }

    foreach (var line in errorLines)
    {
        Console.WriteLine(line);
        System.Diagnostics.Debug.WriteLine(line);
    }
    throw;
}

app.Run();
