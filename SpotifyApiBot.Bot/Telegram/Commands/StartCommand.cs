using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Helpers;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class StartCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["/start"];

		#endregion

		#region Ovverrided Methods
		
		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			var isAdmin = await UnitOfWork.AdminService!.IsAdminAsync(data.From?.Id ?? 0);

			if (isAdmin)
			{
				await client.SendMessage(data.Chat.Id, "Доброго дня пане адмін😏", replyMarkup: KeyboardHelper.GetStartKeyboard(isAdmin));
			}
			else
			{
				await client.SendMessage(data.Chat.Id, "Додавай свої улюблені пісеньки🎶\nЯкщо потрібна допомога із поясненнями як працює бот, натисни кнопочку нижче👇🏻",
					parseMode: ParseMode.MarkdownV2,
					replyMarkup: KeyboardHelper.GetStartKeyboard());
			}
		}

		#endregion
	}
}
