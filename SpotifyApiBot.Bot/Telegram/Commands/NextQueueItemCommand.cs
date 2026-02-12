using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Helpers;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using SpotifyApiBot.Utils.Extensions;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class NextQueueItemCommand : Command<CallbackQuery>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["next_queue"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, CallbackQuery data)
		{
			var isAdmin = await UnitOfWork.AdminService!.IsAdminAsync(data.From?.Id ?? 0);

			if (!isAdmin)
			{
				await client.SendMessage(data.Message?.Chat.Id ?? 0, "Ви не можете виконати цю команду, бо ви не адмін");

				return;
			}

			var trackIndex = data.Message?.Caption?.GetQueueIndex() ?? 0;

			if (TelegramBot.IsAdminControl)
			{
				var queue = await UnitOfWork.QueuedTrackService!.GetQueuedTracksAsync();

				if (trackIndex >= queue.Count)
				{
					return;
				}

				var track = await UnitOfWork.SpotifyApiClient!.GetTrackAsync(queue[trackIndex].SpotifyId?.Replace("spotify:track:", "") ?? "");

				await client.EditMessageMedia(data.Message!.Chat.Id, data.Message!.MessageId, new InputMediaPhoto(InputFile.FromUri(track?.Album?.Images?.FirstOrDefault()?.Url ?? "")));
				await client.EditMessageCaption(data.Message.Chat.Id, data.Message.MessageId,
					parseMode: ParseMode.Html,
					replyMarkup: KeyboardHelper.GetQueueKeyboard(),
					caption: $"<b>{trackIndex + 1}. {track?.Name}</b>\n\n" +
						$"<b><i>Виконавець:</i></b> {string.Join(", ", track?.Artists?.Select(artist => artist.Name) ?? [])}\n" +
						$"<b><i>Альбом:</i></b> {track?.Album?.Name}\n");
			}
			else
			{
				var queue = await UnitOfWork.SpotifyApiClient!.GetPlaybackQueueAsync();

				if (trackIndex >= queue.Count)
				{
					return;
				}

				var track = queue[trackIndex];

				await client.EditMessageMedia(data.Message!.Chat.Id, data.Message!.MessageId, new InputMediaPhoto(InputFile.FromUri(track?.Album?.Images?.FirstOrDefault()?.Url ?? "")));
				await client.EditMessageCaption(data.Message.Chat.Id, data.Message.MessageId,
					parseMode: ParseMode.Html,
					replyMarkup: KeyboardHelper.GetQueueKeyboard(),
					caption: $"<b>{trackIndex + 1}. {track?.Name}</b>\n\n" +
						$"<b><i>Виконавець:</i></b> {string.Join(", ", track?.Artists?.Select(artist => artist.Name) ?? [])}\n" +
						$"<b><i>Альбом:</i></b> {track?.Album?.Name}\n");
			}
		}

		#endregion
	}
}
