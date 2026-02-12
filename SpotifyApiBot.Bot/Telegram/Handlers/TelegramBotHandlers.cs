using System.Reflection;

using SpotifyApiBot.BLL.UOW;
using SpotifyApiBot.Bot.Telegram.Commands.Base;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;

using Serilog;

namespace SpotifyApiBot.Bot.Telegram.Handlers
{
	/// <summary>
	/// Implementation of <see cref="ITelegramBotHandlers"/>.
	/// </summary>
	public class TelegramBotHandlers : ITelegramBotHandlers
	{
		#region Private Fields

		/// <summary>
		/// Telegram bot commands.
		/// </summary>
		private List<ICommand> _commands;

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="TelegramBotHandlers"/> class.
		/// </summary>
		public TelegramBotHandlers()
		{
			_commands = [];
		}

		#endregion

		#region Implementation of ITelegramBotHandlers

		/// <inheritdoc/>
		public void AddCommands(Assembly assembly)
		{
			var commandsTypes = assembly.GetTypes()
				.Where(type => type.Namespace == "SpotifyApiBot.Bot.Telegram.Commands" && !type.IsNested)
				.ToList();

			commandsTypes.ForEach(commandType => _commands.Add((ICommand)Activator.CreateInstance(commandType)!));
		}

		/// <inheritdoc/>
		public Task ErrorHandlerAsync(ITelegramBotClient client, Exception exception, CancellationToken cancellationToken)
		{
			var errorMessage = exception switch
			{
				ApiRequestException apiRequestException => $"Telegram Bot API exception:\n {apiRequestException.ErrorCode}\n {apiRequestException.Message}",
				_ => exception.ToString()
			};

			Log.Error(errorMessage);

			return Task.CompletedTask;
		}

		/// <inheritdoc/>
		public async Task MessagesHandlerAsync(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
		{
			switch (update.Type)
			{
				case UpdateType.Message:
				case UpdateType.CallbackQuery:
					{
						await CommandHandlerAsync(client, update);
					}
					return;
				case UpdateType.InlineQuery:
					{
						await InlineQueryHandlerAsync(client, update.InlineQuery!);
					}
					return;
				case UpdateType.ChosenInlineResult:
					{
						await ChosenInlineResultHandlerAsync(client, update.ChosenInlineResult!);
					}
					return;
				default: return;
			}
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// Find and execute command.
		/// </summary>
		/// <param name="client">Telegram bot api.</param>
		/// <param name="update">Updates from telegram.</param>
		private async Task CommandHandlerAsync(ITelegramBotClient client, Update update)
		{
			foreach (var command in _commands)
			{
				if (await command.TryExecuteAsync(client, update))
				{
					return;
				}
			}
		}

		/// <summary>
		/// Handler for choosen items in inline query.
		/// </summary>
		/// <param name="client">Telegram bot client.</param>
		/// <param name="chosenInlineResult">Choosen inline result.</param>
		private async Task ChosenInlineResultHandlerAsync(ITelegramBotClient client, ChosenInlineResult chosenInlineResult)
		{
			var track = await UnitOfWork.SpotifyApiClient!.GetTrackAsync(chosenInlineResult.ResultId.Replace("spotify:track:", ""));

			Log.Information($"User @{chosenInlineResult.From.Username} queued track \"{string.Join(", ", track.Artists?.Select(a => a.Name) ?? [])} - {track.Name}\"");
		}

		/// <summary>
		/// Inline query handler.
		/// </summary>
		/// <param name="client">Telegram bot client.</param>
		/// <param name="inlineQuery">Inline query.</param>
		private async Task InlineQueryHandlerAsync(ITelegramBotClient client, InlineQuery inlineQuery)
		{
			if (inlineQuery.ChatType != ChatType.Sender)
			{
				return;
			}

			var tracks = (await UnitOfWork.SpotifyApiClient!.SearchAsync(inlineQuery.Query)).Tracks?.TracksInfos ?? [];
			var results = tracks.Select((track, index) => new InlineQueryResultArticle(
				id: $"{track.SpotifyUri}",
				title: $"{track.Name}",
				inputMessageContent: new InputTextMessageContent(track.SpotifyUri ?? "")
			)
			{
				Description = $"{string.Join(", ", track.Artists?.Select(a => a.Name) ?? [])}",
				ThumbnailUrl = track.Album?.Images?.Last().Url
			});

			await client.AnswerInlineQuery(inlineQuery.Id, results, cacheTime: 0);
		}

		#endregion
	}
}
