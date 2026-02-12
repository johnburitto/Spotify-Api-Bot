using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Entities.Entities.Spotify;
using SpotifyApiBot.Bot.Telegram.Commands.Base;
using SpotifyApiBot.Bot.Telegram.StateMachineBase;
using SpotifyApiBot.SpotifyClient.Implementations;

using Telegram.Bot;
using Telegram.Bot.Types;
using SpotifyApiBot.Bot.Telegram.Helpers;

namespace SpotifyApiBot.Bot.Telegram.Commands
{
	/// <summary>
	/// Extension of <see cref="Command{T}"/>.
	/// </summary>
	public class SelectDeviceCommand : Command<Message>
	{
		#region Protected Properties

		/// <inheritdoc/>
		protected override List<string> Names { get; set; } = ["Обрати девайс", "set_device"];

		#endregion

		#region Ovverrided Methods

		/// <inheritdoc/>
		protected override async Task ExecuteAsync(ITelegramBotClient client, Message data)
		{
			var state = await GetStateAsync(data);
			var isAdmin = await UnitOfWork.AdminService!.IsAdminAsync(data.From?.Id ?? 0);

			if (!isAdmin)
			{
				await client.SendMessage(data.Chat.Id, "Ви не можете виконати цю команду, бо ви не адмін");

				return;
			}
			
			if (state == null)
			{
				var devices = (await UnitOfWork.SpotifyApiClient!.GetDevicesAsync()).Devices;

				state = new()
				{
					StateName = "set_device",
					StateObject = devices ?? []
				};

				await client.SendMessage(data.Chat.Id, "Оберіть девайс, на якому буде грати музика", replyMarkup: KeyboardHelper.GetDeviceKeyboard(devices ?? []));
				await StateMachine.SetStateAsync($"{data.From?.Id}_state", state);

				return;
			}
			else if (state.StateName == "set_device")
			{
				var devices = state.StateObject as List<DeviceInfo>;
				var selectedDevice = devices?.Where(device => data.Text?.Contains(device.Name ?? "NONE") ?? false).FirstOrDefault();

				SpotifyApiClient.DeviceId = selectedDevice?.Id;

				await client.SendMessage(data.Chat.Id, $"✅ Ви обрали девайс {selectedDevice?.Name}", replyMarkup: KeyboardHelper.GetStartKeyboard(isAdmin));
				await StateMachine.RemoveStateAsync($"{data.From?.Id}_state");
				
				return;
			}
		}
		
		#endregion
	}
}
