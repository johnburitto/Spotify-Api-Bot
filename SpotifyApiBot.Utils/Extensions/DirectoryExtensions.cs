namespace SpotifyApiBot.Utils.Extensions
{
	/// <summary>
	/// String extension methods.
	/// </summary>
	public static class DirectoryExtensions
	{
		/// <summary>
		/// Gets solution path.
		/// </summary>
		/// <param name="currentDir">Current directory</param>
		/// <returns>Solution path.</returns>
		public static string GetSolutionDirectory(this string currentDir, bool isWeb = false)
		{
			var directoryInfo = new DirectoryInfo(currentDir);

			return isWeb ? directoryInfo?.Parent?.FullName ?? "" : directoryInfo?.Parent?.Parent?.Parent?.Parent?.FullName ?? "";
		}
	}
}
