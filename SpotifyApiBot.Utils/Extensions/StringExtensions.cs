using System.Web;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SpotifyApiBot.Utils.Extensions
{
	/// <summary>
	/// Extensions for creating query strings.
	/// </summary>
	public static class StringExtensions
	{
		#region Constants

		public const string NUMBER_REGEX = @"[0-9]+\.";

		#endregion

		#region Public Methods

		/// <summary>
		/// Trnsforms object properties into query string.
		/// </summary>
		/// <param name="obj">Object.</param>
		/// <returns>Query string.</returns>
		public static string ToQueryString(this object obj)
		{
			if (obj == null)
				return string.Empty;

			var properties = obj.GetType()
				.GetProperties(BindingFlags.Public | BindingFlags.Instance)
				.Where(p => p.CanRead && p.GetValue(obj) != null);

			var query = string.Join("&", properties.Select(p =>
			{
				var value = p.GetValue(obj);
				return $"{HttpUtility.UrlEncode(p.Name)}={HttpUtility.UrlEncode(value.ToString())}";
			}));

			return query.Length > 0 ? "?" + query : string.Empty;
		}

		/// <summary>
		/// Gets queue index.
		/// </summary>
		/// <returns></returns>
		public static int GetQueueIndex(this string data)
		{
			var match = Regex.Match(data, NUMBER_REGEX);

			return int.Parse(match.Value.Replace(".", ""));
		}

		#endregion
	}
}
