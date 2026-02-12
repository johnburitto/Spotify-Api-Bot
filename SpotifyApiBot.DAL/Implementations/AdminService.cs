using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Entities.Entities.Database;
using Microsoft.EntityFrameworkCore;

namespace SpotifyApiBot.DAL.Implementations
{
	/// <summary>
	/// Implementation of <see cref="IAdminService"/>.
	/// </summary>
	public class AdminService : IAdminService
	{
		#region Private Fields

		/// <summary>
		/// Application database context.
		/// </summary>
		private readonly AppDbContext _context;

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="AdminService"/> class.
		/// </summary>
		/// <param name="context">Application database context.</param>
		public AdminService(AppDbContext context)
		{
			_context = context;
			_context.Database.EnsureCreated();
		}

		#endregion

		#region Implementation of IDisposable

		/// <inheritdoc/>
		public Task<bool> IsAdminAsync(long telegramId)
			=> _context.Admins.AnyAsync(a => a.TelegramId == telegramId);

		/// <inheritdoc/>
		public async Task<Admin> SaveAdminAsync(Admin admin)
		{
			var possibleAdmin = await _context.Admins.Where(a => admin.TelegramId == a.TelegramId).FirstOrDefaultAsync();

			if (possibleAdmin != null)
			{
				return possibleAdmin;
			}

			var createdAdmin = await _context.Admins.AddAsync(admin);

			await _context.SaveChangesAsync();

			return createdAdmin.Entity;
		}

		/// <inheritdoc/>
		public async Task SaveAdminsAsync(List<Admin> admins)
		{
			foreach (var admin in admins)
			{
				await SaveAdminAsync(admin);
			}
		}

		#endregion
	}
}
