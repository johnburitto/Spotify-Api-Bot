using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about a token response.
	/// </summary>
	public class TokenResponse
	{
		/// <summary>
		/// Token.
		/// </summary>
		[JsonProperty("access_token")]
		public string? Token { get; set; }

		/// <summary>
		/// Refresh token.
		/// </summary>
		[JsonProperty("refresh_token")]
		public string? RefreshToken { get; set; }

		/// <summary>
		/// Token scope.
		/// </summary>
		[JsonProperty("scope")]
		public string? Scope { get; set; }

		/// <summary>
		/// Token type.
		/// </summary>
		[JsonProperty("token_type")]
		public string? TokenType { get; set; }

		/// <summary>
		/// Expiration time in seconds.
		/// </summary>
		[JsonProperty("expires_in")]
		public int ExpirationTime { get; set; }
	}
}
