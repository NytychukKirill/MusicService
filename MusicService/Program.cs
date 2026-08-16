using Microsoft.EntityFrameworkCore;
using MusicService.Data;
using MusicService.Services;
using Minio;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMinio(configureClient => configureClient
    .WithEndpoint(builder.Configuration["Minio:Endpoint"])
    .WithCredentials(
        builder.Configuration["Minio:AccessKey"],
        builder.Configuration["Minio:SecretKey"])
    .WithSSL(false));

builder.Services.AddScoped<FileStorageService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => "Music Service is running.");

app.UseAuthentication();
app.MapControllers();
app.Run();
