using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about an album.
	/// </summary>
	public class Album
	{
		/// <summary>
		/// Request Url.
		/// </summary>
		[JsonProperty("href")]
		public string? ApiUrl { get; set; }

		/// <summary>
		/// Album id.
		/// </summary>
		public string? Id { get; set; }

		/// <summary>
		/// Album name.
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
		/// Album images information.
		/// </summary>
		public List<ImageInfo>? Images { get; set; }
	}
}
