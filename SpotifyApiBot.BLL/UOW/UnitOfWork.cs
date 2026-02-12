using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.SpotifyClient.Interfaces;

namespace SpotifyApiBot.BLL.UOW
{
	/// <summary>
	/// Holds all services.
	/// </summary>
	public static class UnitOfWork
	{
		#region Public Properties
		
		/// <summary>
		/// Token service.
		/// </summary>
		public static ITokenService? TokenService { get; set; }

		/// <summary>
		/// Admin service.
		/// </summary>
		public static IAdminService? AdminService { get; set; }

		/// <summary>
		/// Queued track service.
		/// </summary>
		public static IQueuedTrackService? QueuedTrackService { get; set; }

		/// <summary>
		/// Sporify Api client.
		/// </summary>
		public static ISpotifyApiClient? SpotifyApiClient { get; set; }

		#endregion
	}
}
