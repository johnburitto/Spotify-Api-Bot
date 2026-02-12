using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about playbackstate.
	/// </summary>
	public class PlaybackStateResponse
	{
		/// <summary>
		/// Device.
		/// </summary>
		public DeviceInfo? Device { get; set; }

		/// <summary>
		/// Repeat state.
		/// </summary>
		[JsonProperty("repeat_state")]
		public string? RepeatState { get; set; }

		/// <summary>
		/// Shuffle state.
		/// </summary>
		[JsonProperty("shuffle_state")]
		public bool ShuffleState { get; set; }

		/// <summary>
		/// Timestamp.
		/// </summary>
		public long Timestamp { get; set; }

		/// <summary>
		/// Progress in milliseconds.
		/// </summary>
		[JsonProperty("progress_ms")]
		public long ProgressInMs { get; set; }

		/// <summary>
		/// Is playing.
		/// </summary>
		[JsonProperty("is_playing")]
		public bool IsPlaying { get; set; }

		/// <summary>
		/// Currently playing track.
		/// </summary>
		[JsonProperty("item")]
		public TrackInfo? Track { get; set; }
	}
}
