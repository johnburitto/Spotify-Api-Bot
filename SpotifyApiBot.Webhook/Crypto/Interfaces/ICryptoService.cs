namespace SpotifyApiBot.Webhook.Crypto.Interfaces
{
	/// <summary>
	/// Describe the behavior of crypto service.
	/// </summary>
	public interface ICryptoService
	{
		/// <summary>
		/// Generates a code challenge for Spotify PKCE auth.
		/// </summary>
		/// <param name="codeVerifier">Code verifier.</param>
		/// <returns>Code challenge.</returns>
		string GenerateCodeChallenge(string codeVerifier);

		/// <summary>
		/// Generates a code verifier for Spotify PKCE auth.
		/// </summary>
		/// <param name="length">Length.</param>
		/// <returns>Code verifier.</returns>
		string GenerateCodeVerifier(int length = 64);
	}
}
