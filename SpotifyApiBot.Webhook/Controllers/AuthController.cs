using SpotifyApiBot.Webhook.Crypto.Interfaces;
using SpotifyApiBot.DAL.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;
using SpotifyApiBot.Entities.Entities.Spotify;

namespace SpotifyApiBot.Webhook.Controllers
{
	/// <summary>
	/// Process auth API requests.
	/// </summary>
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		#region Private Fields

		/// <summary>
		/// Crypto service.
		/// </summary>
		private readonly ICryptoService _cryptoService;

		/// <summary>
		/// Token service.
		/// </summary>
		private readonly ITokenService _tokenService;

		/// <summary>
		/// Admin service.
		/// </summary>
		private readonly IAdminService _adminService;

		/// <summary>
		/// Spotify API config.
		/// </summary>
		private readonly SpotifyApiConfig _config;

		/// <summary>
		/// Http client.
		/// </summary>
		private readonly HttpClient _client;

		/// <summary>
		/// Code verifier.
		/// </summary>
		private static string _codeVerifier = string.Empty;

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="AuthController"/> class.
		/// </summary>
		/// <param name="cryptoService">Crypto service.</param>
		public AuthController(ICryptoService cryptoService, ITokenService tokenService, IAdminService adminService, IOptions<SpotifyApiConfig> config)
		{
			_cryptoService = cryptoService;
			_tokenService = tokenService;
			_adminService = adminService;
			_config = config.Value;
			_client = new HttpClient();
		}

		#endregion

		#region Auth

		/// <summary>
		/// Enterpoint of PKCE auth.
		/// </summary>
		/// <returns>Redirect to aith Url.</returns>
		[HttpGet]
		public async Task<IActionResult> Enterpoint(long userId)
		{
			if (!await _adminService.IsAdminAsync(userId))
			{
				return Redirect("/AuthUI/Index?isAdmin=false");
			}

			_codeVerifier = _cryptoService.GenerateCodeVerifier();

			string codeChallenge = _cryptoService.GenerateCodeChallenge(_codeVerifier);

			return Redirect($"{_config.AuthUrl}/authorize" +
				$"?response_type=code" +
				$"&client_id={_config.ClientId}" +
				$"&redirect_uri={Uri.EscapeDataString(_config.RedirectUrl ?? "")}" +
				$"&scope={Uri.EscapeDataString("user-modify-playback-state user-read-playback-state user-read-currently-playing")}" +
				$"&code_challenge_method=S256" +
				$"&code_challenge={codeChallenge}");
		}

		/// <summary>
		/// Callback endpoint for PKCE auth.
		/// </summary>
		/// <param name="code">Code from Spotify Api.</param>
		/// <returns>Auth token response</returns>
		[HttpGet("callback")]
		public async Task<IActionResult> Callback([FromQuery] string code)
		{
			var response = await _client.PostAsync($"{_config.AuthUrl}/api/token", new FormUrlEncodedContent(
			[
				new("client_id", _config.ClientId ?? ""),
				new("grant_type", "authorization_code"),
				new("code", code),
				new("redirect_uri", _config.RedirectUrl ?? ""),
				new("code_verifier", _codeVerifier)
			]));

			if (!response.IsSuccessStatusCode)
			{
				return BadRequest(await response.Content.ReadAsStringAsync());
			}

			var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(await response.Content.ReadAsStringAsync());

			if (tokenResponse != null)
			{
				await _tokenService.SaveTokenAsync(new()
				{
					AccessToken = tokenResponse.Token,
					RefreshToken = tokenResponse.RefreshToken,
					ExpirationTime = tokenResponse.ExpirationTime,
					LastRefreshDate = DateTime.UtcNow
				});
			}

			return Redirect("/AuthUI/Index?isAdmin=true");
		}

		#endregion
	}
}
