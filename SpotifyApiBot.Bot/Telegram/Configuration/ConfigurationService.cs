using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SpotifyApiBot.Bot.Telegram.Configuration
{
	/// <summary>
	/// Loads configuration from appsettings.json.
	/// </summary>
	public class ConfigurationService
	{
		#region Private Fields

		/// <summary>
		/// Configuration.
		/// </summary>
		private IConfiguration? _configuration;
		
		/// <summary>
		/// Service collection.
		/// </summary>
		private IServiceCollection? _serviceCollection;
		
		/// <summary>
		/// Service provider.
		/// </summary>
		private IServiceProvider? _serviceProvider;

		#endregion

		#region Public Properties

		/// <summary>
		/// Configuration.
		/// </summary>
		public IConfiguration Configuration => GetConfiguration();
		
		/// <summary>
		/// Service collection.
		/// </summary>
		public IServiceCollection ServiceCollection => GetServiceCollection();
		
		/// <summary>
		/// Service provider.
		/// </summary>
		public IServiceProvider ServiceProvider => GetServiceProvider();

		#endregion

		#region Private Methods

		/// <summary>
		/// Gets configuration.
		/// </summary>
		/// <returns>Configuration.</returns>
		private IConfiguration GetConfiguration()
		{
			if (_configuration == null)
			{
				lock (new object())
				{
					_configuration = new ConfigurationBuilder()
						.SetBasePath(Directory.GetCurrentDirectory())
						.AddJsonFile("appsettings.json", optional: false)
						.AddJsonFile("appsettings.Development.json", optional: true)
						.Build();
				}
			}

			return _configuration;
		}

		/// <summary>
		/// Gets service collection.
		/// </summary>
		/// <returns>Service collection.</returns>
		private IServiceCollection GetServiceCollection()
		{
			if (_serviceCollection == null)
			{
				lock (new object())
				{
					_serviceCollection = new ServiceCollection();
				}
			}

			return _serviceCollection;
		}

		/// <summary>
		/// Gets service provider.
		/// </summary>
		/// <returns>Service provider.</returns>
		private IServiceProvider GetServiceProvider()
		{
			_serviceProvider = ServiceCollection.BuildServiceProvider();

			return _serviceProvider;
		}

		/// <summary>
		/// Gets value from configuration.
		/// </summary>
		/// <typeparam name="T">Value type.</typeparam>
		/// <param name="section">Value name.</param>
		/// <returns>Value.</returns>
		public T? GetValue<T>(string section)
			=> Configuration.GetValue<T>(section);

		/// <summary>
		/// Gets configuration section.
		/// </summary>
		/// <param name="section">Section name.</param>
		/// <returns>Value section.</returns>
		public IConfigurationSection GetSection(string section)
			=> Configuration.GetSection(section);

		#endregion
	}
}
