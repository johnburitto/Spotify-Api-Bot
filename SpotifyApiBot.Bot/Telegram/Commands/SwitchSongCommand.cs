using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Entities.Enums;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class SwitchSongCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["⏮️", "⏭️"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			await client.DeleteMessage(data.Chat.Id, data.MessageId);
			
			var isAdmin = await UnitOfWork.AdminService!.IsAdminAsync(data.From?.Id ?? 0);

			if (!isAdmin)
			{
				await client.SendMessage(data.Chat.Id, "Ви не можете виконати цю команду, бо ви не адмін");

				return;
			}

			await UnitOfWork.SpotifyApiClient!.SwitchSongAsync(data.Text == "⏮️" ? TrackDirection.Previous : TrackDirection.Next);
		}

		#endregion
	}
}
