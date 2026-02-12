using Serilog;

using SpotifyApiBot.Bot.Telegram.Handlers;

using Telegram.Bot;
using Telegram.Bot.Polling;

namespace SpotifyApiBot.Bot.Telegram
{
	/// <summary>
	/// Telegram Bot implementation.
	/// </summary>
	public class TelegramBot
	{
		#region Public Properties
		
		/// <summary>
		/// Telegragram bot api client.
		/// </summary>
		public TelegramBotClient? Bot { get; set; }

		/// <summary>
		/// Receiver options for the bot.
		/// </summary>
		public ReceiverOptions? ReceiverOptions { get; set; }

		/// <summary>
		/// Telegram bot handlers.
		/// </summary>
		public ITelegramBotHandlers? Handlers { get; set; }

		/// <summary>
		/// Telegram bot token.
		/// </summary>
		public string Token { get; set; } = string.Empty;

		/// <summary>
		/// Detects if bot use admin control.
		/// </summary>
		public static bool IsAdminControl { get; set; }

		#endregion

		#region Public Methods

		/// <summary>
		/// Start receiving updates from Telegram.
		/// </summary>
		public async Task StartReceivingAsync()
		{
			Log.Information("Bot starts receiving");
			Bot?.StartReceiving(Handlers!.MessagesHandlerAsync, Handlers!.ErrorHandlerAsync, ReceiverOptions);

			await Task.Delay(Timeout.Infinite);
		}

		#endregion
	}
}
