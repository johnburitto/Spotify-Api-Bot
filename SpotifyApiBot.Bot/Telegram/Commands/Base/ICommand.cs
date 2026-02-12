using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Commands.Base
{
	/// <summary>
	/// Descibes logic of command.
	/// </summary>
	public interface ICommand
	{
		/// <summary>
		/// Indicates whether commad was executed.
		/// </summary>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="update">Updates from telegram.</param>
		/// <returns>Indicates whether commad was executed.</returns>
		Task<bool> TryExecuteAsync(ITelegramBotClient client, Update update);
	}
}
