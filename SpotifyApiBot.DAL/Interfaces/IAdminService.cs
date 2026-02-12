using SpotifyApiBot.Entities.Entities.Database;

namespace SpotifyApiBot.DAL.Interfaces
{
	/// <summary>
	/// Describes bahavior for admin services.
	/// </summary>
	public interface IAdminService
	{
		/// <summary>
		/// Saves admin to database.
		/// </summary>
		/// <param name="admin">Admin.</param>
		/// <returns>Saved admin.</returns>
		Task<Admin> SaveAdminAsync(Admin admin);
		
		/// <summary>
		/// Saves admins to database.
		/// </summary>
		/// <param name="admin">Admins.</param>
		/// <returns>Saved admin.</returns>
		Task SaveAdminsAsync(List<Admin> admin);

		/// <summary>
		/// Checks if user is admin.
		/// </summary>
		/// <param name="telegramId">User telegram id.</param>
		/// <returns>Whether user is admin.</returns>
		Task<bool> IsAdminAsync(long telegramId);
	}
}
