using System.Reflection;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Serilog;
using Serilog.Exceptions;

using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Utils.Extensions;
using SpotifyApiBot.DAL.Implementations;
using SpotifyApiBot.Bot.Telegram.Handlers;
using SpotifyApiBot.SpotifyClient.Interfaces;
using SpotifyApiBot.Entities.Entities.Spotify;
using SpotifyApiBot.Entities.Entities.Database;
using SpotifyApiBot.Bot.Telegram.Configuration;
using SpotifyApiBot.SpotifyClient.Implementations;

using Telegram.Bot;
using Telegram.Bot.Polling;

namespace SpotifyApiBot.Bot.Telegram
{
	/// <summary>
	/// Builder for Telegram Bot.
	/// </summary>
	public class BotBuilder
	{
		#region Private Fields

		/// <summary>
		/// Telegram bot.
		/// </summary>
		private TelegramBot _bot;

		#endregion

		#region Public Properties

		/// <summary>
		/// Configuration sevice.
		/// </summary>
		private ConfigurationService? ConfigurationService { get; set; }

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="BotBuilder"/> class.
		/// </summary>
		public BotBuilder()
		{
			_bot = new TelegramBot();
		}

		#endregion

		#region Public Methods

		/// <summary>
		/// Adds configuration service to bot builder.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddConfiguration()
		{
			ConfigurationService = new ConfigurationService();

			return this;
		}

		/// <summary>
		/// Adds bot handlers.
		/// </summary>
		/// <typeparam name="THandlers">Handlers.</typeparam>
		/// <returns>Bot Builder.</returns>
		public BotBuilder AddHandlers<THandlers>() where THandlers : ITelegramBotHandlers, new()
		{
			try
			{
				_bot.Handlers = new THandlers();
				Log.Information("Handlers added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding Handlers: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds bot receive options.
		/// </summary>
		/// <param name="optionsAction">Options action.</param>
		/// <returns>Bot builder.</returns>
		public BotBuilder ConfigureOptions(Action<ReceiverOptions> optionsAction)
		{
			try
			{
				_bot.ReceiverOptions = new ReceiverOptions();
				optionsAction.Invoke(_bot.ReceiverOptions);
				Log.Information("Bot Options added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding Bot Options: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds bot commands from assembly.
		/// </summary>
		/// <param name="assembly">Assembly.</param>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddCommands(Assembly assembly)
		{
			try
			{
				_bot.Handlers?.AddCommands(assembly);
				Log.Information("Commands added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding Commands: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds database context.
		/// </summary>
		/// <typeparam name="TContext">Database context type.</typeparam>
		/// <param name="options">Configure options.</param>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddDbContext<TContext>(Action<DbContextOptionsBuilder> options) where TContext : DbContext
		{
			try
			{
				ConfigurationService?.ServiceCollection.AddDbContext<AppDbContext>(options);
				Log.Information("DbContext added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding DbContext: {e.Message}");
			}

			var dbContext = ConfigurationService?.ServiceProvider.GetService<AppDbContext>();

			return this;
		}

		/// <summary>
		/// Creates database.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder CreateDatabase()
		{
			try
			{
				using (var context = ConfigurationService?.ServiceProvider.GetService<AppDbContext>())
				{
					context?.Database.EnsureCreated();
				}

				Log.Information("Database created added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring creating database: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds services.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddServices()
		{
			try
			{
				ConfigurationService?.ServiceCollection.AddScoped<ITokenService, TokenService>();
				Log.Debug("ITokenService added successfully");
				ConfigurationService?.ServiceCollection.AddScoped<IAdminService, AdminService>();
				Log.Debug("IAdminService added successfully");
				ConfigurationService?.ServiceCollection.AddScoped<IQueuedTrackService, QueuedTrackService>();
				Log.Debug("IQueuedTrackService added successfully");
				ConfigurationService?.ServiceCollection.AddScoped<ISpotifyApiClient, SpotifyApiClient>();
				Log.Debug("ISpotifyApiClient added successfully");
				ConfigurationService?.ServiceCollection.Configure<SpotifyApiConfig>(ConfigurationService?.GetSection("SpotifyApiConfig")!);
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding Services: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds unit of work.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddUnitOfWork()
		{
			try
			{
				UnitOfWork.TokenService = ConfigurationService?.ServiceProvider.GetService<ITokenService>();
				UnitOfWork.AdminService = ConfigurationService?.ServiceProvider.GetService<IAdminService>();
				UnitOfWork.QueuedTrackService = ConfigurationService?.ServiceProvider.GetService<IQueuedTrackService>();
				UnitOfWork.SpotifyApiClient = ConfigurationService?.ServiceProvider.GetService<ISpotifyApiClient>();
				Log.Information("UnitOfWork added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding UnitOfWork: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds standart admins.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddStandartAdmins()
		{
			try
			{
				var adminIds = ConfigurationService?.GetSection("StandartAdminIds").Get<List<long>>();
				UnitOfWork.AdminService?.SaveAdminsAsync(adminIds?.Select(id => new Admin()
				{
					TelegramId = id
				}).ToList() ?? []).Wait();
				Log.Information("Standart admin added successfully");
			}
			catch (Exception e)
			{
				Log.Error($"Error has occured durring adding standart admin: {e.Message}");
			}

			return this;
		}

		/// <summary>
		/// Adds serilog.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder AddSerilog()
		{
			Log.Logger = new LoggerConfiguration()
				.Enrich.FromLogContext()
				.Enrich.WithExceptionDetails()
				.Enrich.WithProperty("Environment", Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"))
				.ReadFrom.Configuration(ConfigurationService!.Configuration)
				.WriteTo.File(
					$"{Directory.GetCurrentDirectory().GetSolutionDirectory()}/logs/log-.txt",
					rollingInterval: RollingInterval.Day,
					retainedFileCountLimit: 7,
					shared: true,
					outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {Message:lj}{NewLine}{Exception}")
				.CreateBootstrapLogger();

			Log.Information("Serilog added successfully");

			return this;
		}

		/// <summary>
		/// Configure bot with token.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public BotBuilder ConfigureBot()
		{
			_bot.Token = ConfigurationService?.GetValue<string>("Token") ?? "";
			_bot.Bot = new TelegramBotClient(_bot.Token);

			return this;
		}

		/// <summary>
		/// Build bot.
		/// </summary>
		/// <returns>Bot builder.</returns>
		public TelegramBot Build()
		{
			Log.Information("Bot builded successfully");

			return _bot;
		}

		#endregion
	}
}
