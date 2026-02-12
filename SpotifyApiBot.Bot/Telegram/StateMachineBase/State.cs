using System.Dynamic;

namespace SpotifyApiBot.Bot.Telegram.StateMachineBase
{
	/// <summary>
	/// Holds information about user state.
	/// </summary>
	public class State
	{
		/// <summary>
		/// State name.
		/// </summary>
		public string? StateName { get; set; }
		
		/// <summary>
		/// State context.
		/// </summary>
		public dynamic StateObject { get; set; } = new ExpandoObject();
	}
}
