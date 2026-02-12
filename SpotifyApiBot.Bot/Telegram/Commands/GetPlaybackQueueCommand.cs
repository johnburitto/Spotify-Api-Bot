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
	public class GetPlaybackQueueCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["Переглянути чергу"];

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

			if (TelegramBot.IsAdminControl)
			{
				var queue = await UnitOfWork.QueuedTrackService!.GetQueuedTracksAsync();

				if (queue.Count == 0)
				{
					await client.SendMessage(data.Chat.Id, "Черга порожня", replyMarkup: KeyboardHelper.GetStartKeyboard(isAdmin));
					
					return;
				}

				var track = await UnitOfWork.SpotifyApiClient!.GetTrackAsync(queue.FirstOrDefault()?.SpotifyId?.Replace("spotify:track:", "") ?? "");

				await client.SendPhoto(data.Chat.Id, InputFile.FromUri(track?.Album?.Images?.FirstOrDefault()?.Url ?? ""),
					parseMode: ParseMode.Html,
					replyMarkup: KeyboardHelper.GetQueueKeyboard(),
					caption: $"<b>1. {track?.Name}</b>\n\n" +
						$"<b><i>Виконавець:</i></b> {string.Join(", ", track?.Artists?.Select(artist => artist.Name) ?? [])}\n" +
						$"<b><i>Альбом:</i></b> {track?.Album?.Name}\n");
			}
			else
			{
				var queue = await UnitOfWork.SpotifyApiClient!.GetPlaybackQueueAsync();
				var track = queue.FirstOrDefault();

				await client.SendPhoto(data.Chat.Id, InputFile.FromUri(track?.Album?.Images?.FirstOrDefault()?.Url ?? ""),
					parseMode: ParseMode.Html,
					replyMarkup: KeyboardHelper.GetQueueKeyboard(),
					caption: $"<b>1. {track?.Name}</b>\n\n" +
						$"<b><i>Виконавець:</i></b> {string.Join(", ", track?.Artists?.Select(artist => artist.Name) ?? [])}\n" +
						$"<b><i>Альбом:</i></b> {track?.Album?.Name}\n");
			}
		}

		#endregion
	}
}
