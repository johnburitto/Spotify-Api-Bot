using System.Reflection;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Handlers
{
	/// <summary>
	/// Describe behaviors for Telegram bot handlers.
	/// </summary>
	public interface ITelegramBotHandlers
	{
		/// <summary>
		/// Handle incoming messages.
		/// </summary>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="update">Updates from telegram.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task MessagesHandlerAsync(ITelegramBotClient client, Update update, CancellationToken cancellationToken);

		/// <summary>
		/// Handle errors.
		/// </summary>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="exception">Error.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task ErrorHandlerAsync(ITelegramBotClient client, Exception exception, CancellationToken cancellationToken);

		/// <summary>
		/// Add commands from assembly.
		/// </summary>
		/// <param name="assembly">Assembly.</param>
		void AddCommands(Assembly assembly);
	}
}
