using System.Text;
using System.Net.Http.Headers;

using Microsoft.Extensions.Options;

using Newtonsoft.Json;

using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Entities.Entities.Spotify;
using SpotifyApiBot.Entities.Enums;
using SpotifyApiBot.SpotifyClient.Interfaces;

namespace SpotifyApiBot.SpotifyClient.Implementations
{
	/// <summary>
	/// Implements behavior of <see cref="ISpotifyApiClient"/>.
	/// </summary>
	public class SpotifyApiClient : ISpotifyApiClient
	{
		#region Private Fields

		/// <summary>
		/// Token service.
		/// </summary>
		private readonly ITokenService _tokenService;

		/// <summary>
		/// Configs for Spotify Api client.
		/// </summary>
		private readonly SpotifyApiConfig _config;

		/// <summary>
		/// Http client.
		/// </summary>
		private readonly HttpClient _client;

		/// <summary>
		/// Spotify auth token.
		/// </summary>
		private string _authToken = string.Empty;

		/// <summary>
		/// Refresh token.
		/// </summary>
		private string _refreshToken = string.Empty;

		/// <summary>
		/// Token expiration date.
		/// </summary>
		private DateTime _tokenExpirationDate;

		#endregion

		#region Private Properties

		/// <summary>
		/// Spotify Api auth token.
		/// </summary>
		private string AuthToken => GetToken();

		#endregion

		#region Public Properties

		/// <summary>
		/// Active device id.
		/// </summary>
		public static string? DeviceId { get; set; }
		
		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="SpotifyApiClient"/> client.
		/// </summary>
		/// <param name="tokenService">Token service.</param>
		/// <param name="config">Spotify Api client configs.</param>
		public SpotifyApiClient(ITokenService tokenService, IOptions<SpotifyApiConfig> config)
		{
			_tokenService = tokenService;
			_config = config.Value;
			_client = new HttpClient();
		}

		#endregion

		#region Implementation of ISpotifyApiClient

		/// <inheritdoc />
		public async Task<TracksResponse> SearchAsync(string search)
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var response = await _client.GetAsync(CreateUrl("search", $"q={search}&type=track&limit={_config.Limit}"));

			return JsonConvert.DeserializeObject<TracksResponse>(await response.Content.ReadAsStringAsync()) ?? new();
		}

		/// <inheritdoc />
		public async Task<DevicesResponse> GetDevicesAsync()
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var response = await _client.GetAsync(CreateUrl("me/player/devices"));
			
			return JsonConvert.DeserializeObject<DevicesResponse>(await response.Content.ReadAsStringAsync()) ?? new();
		}

		/// <inheritdoc />
		public async Task<bool> AddItemToQueueAsync(string trackId)
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var response = await _client.PostAsync(CreateUrl("me/player/queue", $"uri={trackId}&device_id={DeviceId}"), null);

			return response.IsSuccessStatusCode;
		}

		/// <inheritdoc />
		public async Task<bool> SwitchSongAsync(TrackDirection direction)
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var response = await _client.PostAsync(CreateUrl($"me/player/{direction.ToString().ToLower()}", $"device_id={DeviceId}"), null);

			return response.IsSuccessStatusCode;
		}

		/// <inheritdoc />
		public async Task<bool> StartStopPlaybackAsync()
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var playbackState = await GetPlaybackStateAsync();
			var response = await _client.PutAsync(
				CreateUrl($"me/player/" + (playbackState.IsPlaying ? "pause" : "play"),
				$"device_id={DeviceId}"), null);

			return response.IsSuccessStatusCode;
		}

		/// <inheritdoc />
		public async Task<List<TrackInfo>> GetPlaybackQueueAsync()
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var resposne = await _client.GetAsync(CreateUrl("me/player/queue"));
			var result = JsonConvert.DeserializeObject<QueueResponse>(await resposne.Content.ReadAsStringAsync()) ?? new();

			return [result.CurrentlyPlaying, ..result.Queue ?? []];
		}

		/// <inheritdoc />
		public async Task<TrackInfo> GetTrackAsync(string id)
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var resposne = await _client.GetAsync(CreateUrl($"tracks/{id}"));
			
			return JsonConvert.DeserializeObject<TrackInfo>(await resposne.Content.ReadAsStringAsync()) ?? new();
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// Creates url for api request.
		/// </summary>
		/// <param name="url">Url.</param>
		/// <param name="query">Query.</param>
		/// <returns>Api url string.</returns>
		private string CreateUrl(string url, string? query = null, bool isAuth = false)
		{
			return (isAuth ? _config.AuthUrl : _config.ApiUrl) +
				$"/{url}" +
				(string.IsNullOrEmpty(query) ? "" : $"?{query}");
		}

		/// <summary>
		/// Gets auth header
		/// </summary>
		/// <param name="type">Token type.</param>
		/// <param name="token">Bearer toke.</param>
		/// <returns>Auth header.</returns>
		private AuthenticationHeaderValue GetAuthHeader(string type, string token = "")
			=> type switch
			{
				"Basic" => GetBasicAuthHeader(),
				"Bearer" => GetBearerAuthHeader(token),
				_ => GetBasicAuthHeader()
			};

		/// <summary>
		/// Gets basic auth header.
		/// </summary>
		/// <returns>Basic auth header.</returns>
		private AuthenticationHeaderValue GetBasicAuthHeader()
			=> new("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}")));

		/// <summary>
		/// Gets bearer auth header.
		/// </summary>
		/// <param name="token">Auth token.</param>
		/// <returns>Bearer auth token.</returns>
		private AuthenticationHeaderValue GetBearerAuthHeader(string token)
			=> new("Bearer", token);

		/// <summary>
		/// Refreshes Spotify Api auth token.
		/// </summary>
		/// <returns></returns>
		private string GetToken()
		{
			if (string.IsNullOrEmpty(_authToken) || string.IsNullOrEmpty(_refreshToken))
			{
				var token = _tokenService.GetTokenAsync().Result;

				_authToken = token.AccessToken ?? string.Empty;
				_refreshToken = token.RefreshToken ?? string.Empty;
				_tokenExpirationDate = token.LastRefreshDate.AddSeconds(token.ExpirationTime - 60);
			}
			if (DateTime.UtcNow >= _tokenExpirationDate)
			{
				var tokenResponse = RefreshToken().Result;

				_authToken = tokenResponse.Token ?? string.Empty;
				_refreshToken = tokenResponse.RefreshToken ?? string.Empty;
				_tokenExpirationDate = DateTime.UtcNow.AddSeconds(tokenResponse.ExpirationTime - 60);

				var result = _tokenService.RefreshTokenAsync(_authToken, _refreshToken).Result;
			}

			return _authToken;
		}

		/// <summary>
		/// Refreshes Spotify Api auth token.
		/// </summary>
		/// <returns>Refreshed token response.</returns>
		private async Task<TokenResponse> RefreshToken()
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Basic");

			var data = new List<KeyValuePair<string, string>>
			{
				new("grant_type", "refresh_token"),
				new("refresh_token", _refreshToken),
				new("client_id", _config.ClientId ?? "")
			};

			var respose = await _client.PostAsync(CreateUrl("api/token", isAuth: true), new FormUrlEncodedContent(data));

			return JsonConvert.DeserializeObject<TokenResponse>(await respose.Content.ReadAsStringAsync()) ?? new();
		}

		/// <summary>
		/// Gets current palyback state.
		/// </summary>
		/// <returns>Playbake state</returns>
		private async Task<PlaybackStateResponse> GetPlaybackStateAsync()
		{
			_client.DefaultRequestHeaders.Authorization = GetAuthHeader("Bearer", AuthToken);

			var response = await _client.GetAsync(CreateUrl($"me/player"));

			return JsonConvert.DeserializeObject<PlaybackStateResponse>(await response.Content.ReadAsStringAsync()) ?? new();
		}

		#endregion
	}
}
