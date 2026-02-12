using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Commands.Base;
using SpotifyApiBot.Bot.Telegram.Helpers;
using SpotifyApiBot.Utils.Extensions;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class DeleteQueuedSongCommand : Command<CallbackQuery>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["delete_track"];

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

			var trackIndex = data.Message?.Caption?.GetQueueIndex() - 1 ?? 0;
			var queue = await UnitOfWork.QueuedTrackService!.GetQueuedTracksAsync();
			var queueTrack = queue[trackIndex];

			await UnitOfWork.QueuedTrackService!.DeleteQueuedTrackAsync(queueTrack?.Id ?? new());

			queue = await UnitOfWork.QueuedTrackService!.GetQueuedTracksAsync();

			if (queue.Count == 1)
			{
				trackIndex = 0;
			}
			else if (queue.Count == 0)
			{
				await client.DeleteMessage(data.Message!.Chat.Id, data.Message!.MessageId);
				await client.SendMessage(data.Message.Chat.Id, "Черга порожня");

				return;
			}

			queueTrack = queue[trackIndex];
			
			var track = await UnitOfWork.SpotifyApiClient!.GetTrackAsync(queueTrack.SpotifyId?.Replace("spotify:track:", "") ?? "");

			await client.EditMessageMedia(data.Message!.Chat.Id, data.Message!.MessageId, new InputMediaPhoto(InputFile.FromUri(track?.Album?.Images?.FirstOrDefault()?.Url ?? "")));
			await client.EditMessageCaption(data.Message.Chat.Id, data.Message.MessageId,
				parseMode: ParseMode.Html,
				replyMarkup: KeyboardHelper.GetQueueKeyboard(),
				caption: $"<b>{trackIndex + 1}. {track?.Name}</b>\n\n" +
					$"<b><i>Виконавець:</i></b> {string.Join(", ", track?.Artists?.Select(artist => artist.Name) ?? [])}\n" +
					$"<b><i>Альбом:</i></b> {track?.Album?.Name}\n");
		}

		#endregion
	}
}
