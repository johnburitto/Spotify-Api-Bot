using System.Text;
using System.Security.Cryptography;

using SpotifyApiBot.Webhook.Crypto.Interfaces;

namespace SpotifyApiBot.Webhook.Crypto.Implementations
{
	/// <summary>
	/// Implementation of <see cref="ICryptoService"/>.
	/// </summary>
	public class CryptoService : ICryptoService
	{
		#region Constatnts

		/// <summary>
		/// Chars used for code verifier generation.
		/// </summary>
		public const string CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";

		#endregion

		#region Implementation of ICryptoService

		/// <inheritdoc/>
		public string GenerateCodeChallenge(string codeVerifier)
		{
			using (var sha = SHA256.Create())
			{
				byte[] hashBytes = sha.ComputeHash(Encoding.ASCII.GetBytes(codeVerifier));
				
				return Convert.ToBase64String(hashBytes)
					.Replace("+", "-")
					.Replace("/", "_")
					.TrimEnd('=');
			}
		}

		/// <inheritdoc/>
		public string GenerateCodeVerifier(int length = 64)
		{
			var randomBytes = new byte[length];
			
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(randomBytes);

				var sb = new StringBuilder(length);

				foreach (var b in randomBytes)
				{
					sb.Append(CHARS[b % CHARS.Length]);
				}

				return sb.ToString();
			}
		}

		#endregion
	}
}
