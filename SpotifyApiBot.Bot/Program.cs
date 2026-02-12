using System.Reflection;

using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.Bot.Telegram;
using SpotifyApiBot.Utils.Extensions;
using SpotifyApiBot.Bot.Telegram.Handlers;

using Microsoft.EntityFrameworkCore;

var botBuilder = new BotBuilder();

botBuilder.AddConfiguration()
	.AddSerilog()
	.AddHandlers<TelegramBotHandlers>()
	.ConfigureOptions(options =>
	{
		options.AllowedUpdates = [];
		options.DropPendingUpdates = true;
	})
	.AddCommands(Assembly.GetExecutingAssembly())
	.ConfigureBot()
	.AddDbContext<AppDbContext>(options =>
	{
		options.UseSqlite($"Data Source={Directory.GetCurrentDirectory().GetSolutionDirectory()}\\app.db");
	})
	.CreateDatabase()
	.AddServices()
	.AddUnitOfWork()
	.AddStandartAdmins();

var bot = botBuilder.Build();

await bot.StartReceivingAsync();