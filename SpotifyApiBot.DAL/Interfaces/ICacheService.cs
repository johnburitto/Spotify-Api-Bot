namespace SpotifyApiBot.DAL.Interfaces
{
	/// <summary>
	/// Describes behaviour of cache service.
	/// </summary>
	public interface ICacheService
	{
		/// <summary>
		/// Sets value to cache.
		/// </summary>
		/// <typeparam name="T">Value type.</typeparam>
		/// <param name="key">Key to value.</param>
		/// <param name="value">Value.</param>
		/// <returns>Saved value.</returns>
		Task<T> SetValueAsync<T>(string key, T value);
		
		/// <summary>
		/// Gets value from cache.
		/// </summary>
		/// <typeparam name="T">Value type.</typeparam>
		/// <param name="key">Key to value.</param>
		/// <returns>Value.</returns>
		Task<T?> GetValueAsync<T>(string key);
		
		/// <summary>
		/// Remove data from cache.
		/// </summary>
		/// <param name="key">Key to value.</param>
		Task RemoveDataAsync(string key);

		/// <summary>
		/// Checks if data us cached.
		/// </summary>
		/// <param name="key">Key to value.</param>
		/// <returns>Whether value is cached.</returns>
		Task<bool> IsDataCachedAsync(string key);
	}
}
