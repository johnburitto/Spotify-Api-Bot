using SpotifyApiBot.Entities.Enums;
using SpotifyApiBot.Bot.Telegram.StateMachineBase;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SpotifyApiBot.Bot.Telegram.Commands.Base
{
	/// <summary>
	/// Abstract class that describes command logic.
	/// </summary>
	public abstract class Command<T> : ICommand where T : class
	{
		#region Protected Properties

		/// <summary>
		/// Command names.
		/// </summary>
		protected virtual List<string> Names { get; set; } = [];

		/// <summary>
		/// Defines command type.
		/// </summary>
		protected CommandType Type => GetCommandType();

		#endregion

		#region Implementation of ICommand

		/// <inheritdoc/>
		public async Task<bool> TryExecuteAsync(ITelegramBotClient client, Update update)
		{
			var state = await GetStateAsync(update);
			var command = state != null ? state.StateName ?? "" : GetCommand(update);

			if (CanBeExecuted(command))
			{
				await ExecuteActionAsync(client, update);

				return true;
			}

			return false;
		}

		#endregion

		#region Virtual Methods

		/// <summary>
		/// Command logic.
		/// </summary>
		/// <typeparam name="T">Update type.</typeparam>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="data">Update data.</param>
		protected virtual Task ExecuteAsync(ITelegramBotClient client, T data)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Check if command can be executed.
		/// </summary>
		/// <param name="message"></param>
		/// <returns>Indicates whether commad can be executed.</returns>
		protected virtual bool CanBeExecuted(string message)
		{
			return Names.Any(name => message.Contains(name, StringComparison.CurrentCultureIgnoreCase));
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// Get command and its method by command type.
		/// </summary>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="update">Update data.</param>
		/// <returns>Command and its method.</returns>
		private string GetCommand(Update update)
			=> Type switch
			{
				CommandType.Message => update.Message?.Text ?? "",
				CommandType.CallbackQuery => update.CallbackQuery?.Data ?? "",
				_ => throw new NotImplementedException()
			};

		/// <summary>
		/// Gets user state.
		/// </summary>
		/// <param name="update">Update data.</param>
		/// <returns>User state.</returns>
		private Task<State?> GetStateAsync(Update update)
			=> Type switch
			{
				CommandType.Message => StateMachine.GetStateAsync($"{update.Message?.From?.Id}_state"),
				CommandType.CallbackQuery => StateMachine.GetStateAsync($"{update.CallbackQuery?.From?.Id}_state"),
				_ => throw new NotImplementedException()
			};

		/// <summary>
		/// Executes command action.
		/// </summary>
		/// <param name="client">Telegram bot api client.</param>
		/// <param name="update">Update data.</param>
		private Task ExecuteActionAsync(ITelegramBotClient client, Update update)
			=> Type switch
			{
				CommandType.Message => ExecuteAsync(client, (update.Message as T)!),
				CommandType.CallbackQuery => ExecuteAsync(client, (update.CallbackQuery as T)!),
				_ => throw new NotImplementedException()
			};

		/// <summary>
		/// Gets command type.
		/// </summary>
		/// <returns>Command type.</returns>
		private CommandType GetCommandType()
			=> (CommandType)Enum.Parse(typeof(CommandType), typeof(T).Name);

		#endregion

		#region Protected Methods

		/// <summary>
		/// Gets user state.
		/// </summary>
		/// <param name="message">Message.</param>
		/// <returns>User state.</returns>
		protected Task<State?> GetStateAsync(Message message)
			=> GetStateAsync(new Update()
			{
				Message = message
			});

		/// <summary>
		/// Gets user state.
		/// </summary>
		/// <param name="callbackQuery">Callback query.</param>
		/// <returns>User state.</returns>
		protected Task<State?> GetStateAsync(CallbackQuery callbackQuery)
			=> GetStateAsync(new Update()
			{
				CallbackQuery = callbackQuery
			});

		#endregion
	}
}
