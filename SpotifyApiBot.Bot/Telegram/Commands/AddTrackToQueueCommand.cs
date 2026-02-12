using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class AddTrackToQueueCommand : Command<Message>
	{
		#region Protected Fields

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["spotify:track:"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			var trackId = data.Text;

			await client.DeleteMessage(data.Chat.Id, data.Id);
			
			if (TelegramBot.IsAdminControl)
			{
				var queuedTrack = await UnitOfWork.QueuedTrackService!.CreateQueuedTrackAsync(new()
				{
					SpotifyId = trackId
				});

				if (queuedTrack != null)
				{
					await client.SendMessage(data.Chat.Id, $"✅ Пісню передано на підтвердження адміну");
				}
				else
				{
					await client.SendMessage(data.Chat.Id, $"❌ Пісню не було додано, спробуйте пізніше");
				}

				return;
			}

			if (await UnitOfWork.SpotifyApiClient!.AddItemToQueueAsync(trackId ?? ""))
			{
				await client.SendMessage(data.Chat.Id, $"✅ Пісню додано до черги");
			}
			else
			{
				await client.SendMessage(data.Chat.Id, $"❌ Пісню не було додано, спробуйте пізніше");
			}
		}

		#endregion
	}
}
