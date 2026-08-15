using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using MusicService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthentication();
app.MapControllers();

app.Run();
