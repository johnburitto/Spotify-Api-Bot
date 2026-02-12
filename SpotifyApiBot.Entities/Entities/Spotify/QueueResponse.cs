using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about playback queue.
	/// </summary>
	public class QueueResponse
	{
		/// <summary>
		/// Currently playing track.
		/// </summary>
		[JsonProperty("currently_playing")]
		public TrackInfo? CurrentlyPlaying { get; set; }

		/// <summary>
		/// Playback queue.
		/// </summary>
		public List<TrackInfo>? Queue { get; set; }
	}
}
