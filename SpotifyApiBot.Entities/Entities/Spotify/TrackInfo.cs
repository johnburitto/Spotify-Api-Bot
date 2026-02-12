using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about a track.
	/// </summary>
	public class TrackInfo
	{
		/// <summary>
		/// Request Url.
		/// </summary>
		[JsonProperty("href")]
		public string? ApiUrl { get; set; }

		/// <summary>
		/// Track id.
		/// </summary>
		public string? Id { get; set; }

		/// <summary>
		/// Track name.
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

		/// <summary>
		/// Song artists.
		/// </summary>
		public List<Artist>? Artists { get; set; }

		/// <summary>
		/// Album.
		/// </summary>
		public Album? Album { get; set; }
	}
}
