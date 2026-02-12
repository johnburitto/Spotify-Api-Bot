using System.ComponentModel.DataAnnotations;

namespace SpotifyApiBot.Entities.Entities.Database
{
	/// <summary>
	/// Holds indormation about admin entity.
	/// </summary>
	public class Admin
	{
		/// <summary>
		/// Token Id.
		/// </summary>
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();

		/// <summary>
		/// Admin Telegran id.
		/// </summary>
		public long TelegramId { get; set; }
	}
}
