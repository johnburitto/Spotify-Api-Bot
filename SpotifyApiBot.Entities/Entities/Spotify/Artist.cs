using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about an artist.
	/// </summary>
	public class Artist
	{
		/// <summary>
		/// Request Url.
		/// </summary>
		[JsonProperty("href")]
		public string? ApiUrl { get; set; }

		/// <summary>
		/// Artist id.
		/// </summary>
		public string? Id { get; set; }

		/// <summary>
		/// Artist name.
		/// </summary>
		public string? Name { get; set; }

		/// <summary>
		/// Spotify Uri of the resourse.
		/// </summary>
		[JsonProperty("uri")]
		public string? SpotifyUri { get; set; }

		/// <summary>
		/// Eternal urls.
		/// </summary>
		[JsonProperty("external_urls")]
		public ExternalUrls? ExternalUrls { get; set; }
	}
}
