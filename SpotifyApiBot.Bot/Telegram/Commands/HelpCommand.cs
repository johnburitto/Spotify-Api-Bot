using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class HelpCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["ℹ️ Допомога"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			await client.SendMessage(data.Chat.Id, "Щоб додати пісню до черги, введи в поле для повідомель @disco_brewery_bot та назву потрібної пісні. Потім зі списку обери її та насолоджуйся✨",
				parseMode: ParseMode.Html);
		}

		#endregion
	}
}
