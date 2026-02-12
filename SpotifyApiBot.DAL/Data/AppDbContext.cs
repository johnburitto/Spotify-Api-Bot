using SpotifyApiBot.Entities.Entities.Database;

using Microsoft.EntityFrameworkCore;

namespace SpotifyApiBot.DAL.Data
{
	/// <summary>
	/// Application database context.
	/// </summary>
	public class AppDbContext : DbContext
	{
		#region DbSets
		
		/// <summary>
		/// Tokens db set.
		/// </summary>
		public DbSet<Token> Tokens { get; set; }

		/// <summary>
		/// Admins db set.
		/// </summary>
		public DbSet<Admin> Admins { get; set; }

		/// <summary>
		/// Queued tracks db set.
		/// </summary>
		public DbSet<QueuedTrack> QueuedTracks { get; set; }

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="AppDbContext"/> class.
		/// </summary>
		/// <param name="options"></param>
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{

		}
		
		#endregion
	}
}
