using System.ComponentModel.DataAnnotations;

namespace SpotifyApiBot.Entities.Entities.Database
{
	/// <summary>
	/// Holds indormation about token entity.
	/// </summary>
	public class Token
	{
		/// <summary>
		/// Token Id.
		/// </summary>
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();

		/// <summary>
		/// Access token.
		/// </summary>
		public string? AccessToken { get; set; }

		/// <summary>
		/// Refresh token.
		/// </summary>
		public string? RefreshToken { get; set; }

		/// <summary>
		/// Expiration time in seconds.
		/// </summary>
		public int ExpirationTime { get; set; }

		/// <summary>
		/// Last refresh date.
		/// </summary>
		public DateTime LastRefreshDate { get; set; }
	}
}
