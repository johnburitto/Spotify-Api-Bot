using Microsoft.Extensions.Caching.Memory;

using SpotifyApiBot.DAL.Interfaces;

namespace SpotifyApiBot.DAL.Implementations
{
	/// <summary>
	/// Implementation of <see cref="ICacheService"/>.
	/// </summary>
	public class CacheService : ICacheService
	{
		#region Private Fields
		
		/// <summary>
		/// Caches service
		/// </summary>
		private static CacheService? _instance;
		
		/// <summary>
		/// Cache provider.
		/// </summary>
		private MemoryCache _cache = new(new MemoryCacheOptions());

		#endregion

		#region Public Properties

		/// <summary>
		/// Cache service.
		/// </summary>
		public static CacheService Instance => GetInstance();

		#endregion

		#region Implementation of ICacheService

		/// <inheritdoc/>
		public Task<T?> GetValueAsync<T>(string key)
			=> Task.FromResult(_cache.Get<T>(key));

		/// <inheritdoc/>
		public Task<bool> IsDataCachedAsync(string key)
			=> Task.FromResult(_cache.TryGetValue(key, out var _));

		/// <inheritdoc/>
		public Task RemoveDataAsync(string key)
		{
			_cache.Remove(key);

			return Task.CompletedTask;
		}

		/// <inheritdoc/>
		public Task<T> SetValueAsync<T>(string key, T value)
			=> Task.FromResult(_cache.Set(key, value));

		#endregion

		#region Private Fields

		/// <summary>
		/// Returns or creates instance of cache service if its null.
		/// </summary>
		/// <returns></returns>
		private static CacheService GetInstance()
		{
			if (_instance == null)
			{
				lock (new object())
				{
					_instance = new CacheService();
				}
			}

			return _instance;
		}

		#endregion
	}
}
