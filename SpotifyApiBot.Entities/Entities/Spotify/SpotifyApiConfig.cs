namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds all necessary configs for Spotify API client.
	/// </summary>
	public class SpotifyApiConfig
	{
		/// <summary>
		/// Api url.
		/// </summary>
		public string? AuthUrl { get; set; }

		/// <summary>
		/// Api url.
		/// </summary>
		public string? ApiUrl { get; set; }

		/// <summary>
		/// Redirect url.
		/// </summary>
		public string? RedirectUrl { get; set; }

		/// <summary>
		/// Client id.
		/// </summary>
		public string? ClientId { get; set; }

		/// <summary>
		/// Client secret.
		/// </summary>
		public string? ClientSecret { get; set; }

		/// <summary>
		/// Search limit.
		/// </summary>
		public int Limit { get; set; }
	}
}
