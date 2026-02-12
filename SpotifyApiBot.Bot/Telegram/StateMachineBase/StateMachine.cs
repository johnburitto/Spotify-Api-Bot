using SpotifyApiBot.DAL.Implementations;

namespace SpotifyApiBot.Bot.Telegram.StateMachineBase
{
	/// <summary>
	/// State machine for complex user commands.
	/// </summary>
	public class StateMachine
	{
		#region Public Methods

		/// <summary>
		/// Gets user state.
		/// </summary>
		/// <param name="key">Key to state.</param>
		/// <returns>User state.</returns>
		public static Task<State?> GetStateAsync(string key)
			=> CacheService.Instance.GetValueAsync<State>(key);

		/// <summary>
		/// Set user state.
		/// </summary>
		/// <param name="key">Key to state.</param>
		/// <param name="value">User state.</param>
		/// <returns>Saved user state.</returns>
		public static Task<State> SetStateAsync(string key, State value)
			=> CacheService.Instance.SetValueAsync(key, value);

		/// <summary>
		/// Remove user state.
		/// </summary>
		/// <param name="key">Key to state.</param>
		public static Task RemoveStateAsync(string key)
			=> CacheService.Instance.RemoveDataAsync(key);

		/// <summary>
		/// Check is user state already saved.
		/// </summary>
		/// <param name="key">Key to state.</param>
		/// <returns>Whether user state already saved.</returns>
		public static Task<bool> IsDataCached(string key)
			=> CacheService.Instance.IsDataCachedAsync(key);

		#endregion
	}
}
