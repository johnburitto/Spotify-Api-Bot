using System.ComponentModel.DataAnnotations;

namespace SpotifyApiBot.Entities.Entities.Database
{
	/// <summary>
	/// Holds information about queued track.
	/// </summary>
	public class QueuedTrack
	{
		/// <summary>
		/// Queued track Id.
		/// </summary>
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();
	
		/// <summary>
		/// Queued track spotify id.
		/// </summary>
		public string? SpotifyId { get; set; }

		/// <summary>
		/// Date of queuing.
		/// </summary>
		public DateTime AddedDate { get; set; } = DateTime.UtcNow;
	}
}
