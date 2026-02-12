using SpotifyApiBot.Entities.Enums;
using SpotifyApiBot.Entities.Entities.Spotify;

namespace SpotifyApiBot.SpotifyClient.Interfaces
{
	/// <summary>
	/// Describes behavior of a Spotify API client.
	/// </summary>
	public interface ISpotifyApiClient
	{
		/// <summary>
		/// Searches for a track, album, or artist.
		/// </summary>
		/// <param name="search">Search string.</param>
		/// <returns>Result of search.</returns>
		Task<TracksResponse> SearchAsync(string search);

		/// <summary>
		/// Get active devices.
		/// </summary>
		/// <returns>List of devices.</returns>
		Task<DevicesResponse> GetDevicesAsync();

		/// <summary>
		/// Adds track to queue.
		/// </summary>
		/// <param name="trackId">Track id.</param>
		/// <returns>Whether track is added ot not.</returns>
		Task<bool> AddItemToQueueAsync(string trackId);

		/// <summary>
		/// Switches song due to direction.
		/// </summary>
		/// <param name="direction">Song direction.</param>
		/// <returns>Whether track is switched ot not.</returns>
		Task<bool> SwitchSongAsync(TrackDirection direction);

		/// <summary>
		/// Starts or stops playback.
		/// </summary>
		/// <returns>Whether track is playback started/stoped.</returns>
		Task<bool> StartStopPlaybackAsync();

		/// <summary>
		/// Gets playback queue.
		/// </summary>
		/// <returns>Playback queue.</returns>
		Task<List<TrackInfo>> GetPlaybackQueueAsync();

		/// <summary>
		/// Gets track info by id.
		/// </summary>
		/// <param name="id">Track id.</param>
		/// <returns>Tarcks info.</returns>
		Task<TrackInfo> GetTrackAsync(string id);
	}
}
