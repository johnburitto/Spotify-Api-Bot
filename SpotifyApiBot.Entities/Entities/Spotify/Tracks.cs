using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information from tracks search result.
	/// </summary>
	public class Tracks
	{
		/// <summary>
		/// Request Url.
		/// </summary>
		[JsonProperty("href")]
		public string? ApiUrl { get; set; }

		/// <summary>
		/// Request item's limit
		/// </summary>
		public int Limit { get; set; }

		/// <summary>
		/// Url of next page of request.
		/// </summary>
		public string? Next { get; set; }

		/// <summary>
		/// Request item's offset.
		/// </summary>
		public int Offset { get; set; }

		/// <summary>
		/// Url of next page of request.
		/// </summary>
		public string? Previous { get; set; }

		/// <summary>
		/// Total number of serched items.
		/// </summary>
		public int Total { get; set; }

		/// <summary>
		/// Track infos.
		/// </summary>
		[JsonProperty("items")]
		public List<TrackInfo>? TracksInfos { get; set; }
	}
}
