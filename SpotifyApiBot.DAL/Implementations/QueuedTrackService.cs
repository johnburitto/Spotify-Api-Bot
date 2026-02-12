using Microsoft.EntityFrameworkCore;
using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Entities.Entities.Database;

namespace SpotifyApiBot.DAL.Implementations
{
	/// <summary>
	/// Implementation of <see cref="IQueuedTrackService"/>.
	/// </summary>
	public class QueuedTrackService : IQueuedTrackService
	{
		#region Private Fields

		/// <summary>
		/// Application database context.
		/// </summary>
		private readonly AppDbContext _context;

		#endregion

		#region Constructor
		
		/// <summary>
		/// Creates instance of <see cref="QueuedTrackService"/> class.
		/// </summary>
		/// <param name="context">Application database context.</param>
		public QueuedTrackService(AppDbContext context)
		{
			_context = context;
		}

		#endregion

		#region Implementation of IQueuedTrackService

		/// <inheritdoc/>
		public async Task<QueuedTrack> CreateQueuedTrackAsync(QueuedTrack track)
		{
			var createdTrack = _context.QueuedTracks.Add(track);
			
			await _context.SaveChangesAsync();

			return createdTrack.Entity;
		}

		/// <inheritdoc/>
		public async Task DeleteQueuedTrackAsync(Guid id)
		{
			var track = await _context.QueuedTracks.Where(t => t.Id == id).FirstOrDefaultAsync();

			if (track != null)
			{
				_context.QueuedTracks.Remove(track);
				await _context.SaveChangesAsync();
			}
		}

		/// <inheritdoc/>
		public Task<List<QueuedTrack>> GetQueuedTracksAsync()
			=> _context.QueuedTracks.OrderBy(qt => qt.AddedDate).ToListAsync();

		#endregion
	}
}
