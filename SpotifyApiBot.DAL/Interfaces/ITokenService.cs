using SpotifyApiBot.Entities.Entities.Database;

namespace SpotifyApiBot.DAL.Interfaces
{
	/// <summary>
	/// Describes behavior of token service.
	/// </summary>
	public interface ITokenService
	{
		/// <summary>
		/// Saves token to database.
		/// </summary>
		/// <param name="token">Token.</param>
		/// <returns>Created token.</returns>
		Task<Token> SaveTokenAsync(Token token);

		/// <summary>
		/// Gets access token.
		/// </summary>
		/// <returns>Access token</returns>
		Task<Token> GetTokenAsync();

		/// <summary>
		/// Updates token last refresh date.
		/// </summary>
		/// <param name="accessToken">New access token.</param>
		/// <param name="refreshToken">Refresh token.</param>
		/// <returns>Refreshed token.</returns>
		Task<Token?> RefreshTokenAsync(string accessToken, string refreshToken);
	}
}
