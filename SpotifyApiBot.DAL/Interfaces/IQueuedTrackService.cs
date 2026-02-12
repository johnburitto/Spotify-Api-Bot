using SpotifyApiBot.Entities.Entities.Database;

namespace SpotifyApiBot.DAL.Interfaces
{
	/// <summary>
	/// Describes behaviour of queued track service.
	/// </summary>
	public interface IQueuedTrackService
	{
		/// <summary>
		/// Gets all queued tracks from db.
		/// </summary>
		/// <returns>List of queued tracks.</returns>
		Task<List<QueuedTrack>> GetQueuedTracksAsync();

		/// <summary>
		/// Add queue track to db.
		/// </summary>
		/// <param name="track">Track.</param>
		/// <returns>Added track</returns>
		Task<QueuedTrack> CreateQueuedTrackAsync(QueuedTrack track);

		/// <summary>
		/// Deletes queued track from db.
		/// </summary>
		/// <param name="id">Track id.</param>
		Task DeleteQueuedTrackAsync(Guid id);
	}
}
