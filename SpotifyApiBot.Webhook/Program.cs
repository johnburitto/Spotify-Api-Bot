using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Utils.Extensions;
using SpotifyApiBot.DAL.Implementations;
using SpotifyApiBot.Entities.Entities.Spotify;
using SpotifyApiBot.Webhook.Crypto.Interfaces;
using SpotifyApiBot.Webhook.Crypto.Implementations;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddControllersWithViews();

// Configure configs
builder.Configuration.AddUserSecrets<Program>();
builder.Services.Configure<SpotifyApiConfig>(builder.Configuration.GetSection("SpotifyApiConfig"));

// Add db Context
builder.Services.AddDbContext<AppDbContext>(options =>
{
	options.UseSqlite($"Data Source={Directory.GetCurrentDirectory().GetSolutionDirectory(true)}\\app.db");
});

// Register dependencies
builder.Services.AddScoped<ICryptoService, CryptoService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAdminService, AdminService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=AuthUI}/{action=Index}/{id?}");

app.Run();
