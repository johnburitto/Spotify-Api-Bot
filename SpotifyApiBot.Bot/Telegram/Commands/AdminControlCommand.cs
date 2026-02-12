using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Helpers;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class AdminControlCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["Черга під контролем адміна"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			var isAdmin = await UnitOfWork.AdminService!.IsAdminAsync(data.From?.Id ?? 0);

			if (!isAdmin)
			{
				await client.SendMessage(data.Chat.Id, "Ви не можете виконати цю команду, бо ви не адмін");

				return;
			}
			else
			{
				TelegramBot.IsAdminControl = !TelegramBot.IsAdminControl;

				if (TelegramBot.IsAdminControl)
				{
					await client.SendMessage(data.Chat.Id, "Тепер адмін контролює додавання пісень у чергу ✅", replyMarkup: KeyboardHelper.GetStartKeyboard(isAdmin));
				}
				else
				{
					await client.SendMessage(data.Chat.Id, "Тепер пісні додаються напряму в чергу ✅", replyMarkup: KeyboardHelper.GetStartKeyboard(isAdmin));
				}
			}
		}

		#endregion
	}
}
