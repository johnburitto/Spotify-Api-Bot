using SpotifyApiBot.Entities.Entities.Spotify;
using SpotifyApiBot.Entities.Enums;

using Telegram.Bot.Types.ReplyMarkups;

namespace SpotifyApiBot.Bot.Telegram.Helpers
{
	/// <summary>
	/// Helper for creating bot reply keyboards markups.
	/// </summary>
	public static class KeyboardHelper
	{
		#region Public Properties

		/// <summary>
		/// Empty keyboard.
		/// </summary>
		public static ReplyKeyboardRemove Empty = new ReplyKeyboardRemove();

		#endregion

		#region Public Methods

		/// <summary>
		/// Creates start keyboard.
		/// </summary>
		/// <param name="isAdmin">Is user admin.</param>
		/// <returns>Reply keyboard markup.</returns>
		public static ReplyKeyboardMarkup GetStartKeyboard(bool isAdmin = false)
		{
			var keyboard = new ReplyKeyboardMarkup()
			{
				ResizeKeyboard = true
			};

			if (isAdmin)
			{
				keyboard.AddNewRow("Переглянути чергу");
				keyboard.AddNewRow([
						new("⏮️"),
						new("⏯️"),
						new("⏭️"),
					]);
				keyboard.AddNewRow("Обрати девайс");
			}

			keyboard.AddNewRow("ℹ️ Допомога");

			if (isAdmin)
			{
				keyboard.AddNewRow("Черга під контролем адміна " + (TelegramBot.IsAdminControl ? "✅" : "❌"));
			}

			return keyboard;
		}

		/// <summary>
		/// Creates keyboard with spotify devices.
		/// </summary>
		/// <param name="devices">Spotify devices.</param>
		/// <returns>Keyboard with spotify devices.</returns>
		public static ReplyKeyboardMarkup GetDeviceKeyboard(List<DeviceInfo> devices)
		{
			var keyboard = new ReplyKeyboardMarkup()
			{
				ResizeKeyboard = true
			};

			devices.Select(device => (device.Type == DeviceType.Computer ? "🖥️" : "📱") + $" {device.Name}")
				.ToList()
				.ForEach(device => keyboard.AddNewRow(device));

			return keyboard;
		}

		/// <summary>
		/// Creates keyboard for listing queue.
		/// </summary>
		/// <returns>Keyboard for listing queue.</returns>
		public static InlineKeyboardMarkup GetQueueKeyboard()
		{
			var keyboard = new InlineKeyboardMarkup();

			keyboard.AddNewRow(
					[
						InlineKeyboardButton.WithCallbackData("<<", "previous_queue"),
						InlineKeyboardButton.WithCallbackData(">>", "next_queue"),
					]);

			if (TelegramBot.IsAdminControl)
			{
				keyboard.AddNewRow(InlineKeyboardButton.WithCallbackData("✅", $"add_track"), InlineKeyboardButton.WithCallbackData("❌", $"delete_track"));
			}

			return keyboard;
		}

		#endregion
	}
}
