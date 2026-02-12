using SpotifyApiBot.DAL.Data;
using SpotifyApiBot.DAL.Interfaces;
using SpotifyApiBot.Entities.Entities.Database;
using Microsoft.EntityFrameworkCore;

namespace SpotifyApiBot.DAL.Implementations
{
	/// <summary>
	/// Implements behavior of <see cref="ITokenService"/>.
	/// </summary>
	public class TokenService : ITokenService
	{
		#region Private Fields

		/// <summary>
		/// Application database context.
		/// </summary>
		private readonly AppDbContext _context;

		#endregion

		#region Constructor

		/// <summary>
		/// Creates instance of <see cref="TokenService"/> class.
		/// </summary>
		/// <param name="context">Application database context.</param>
		public TokenService(AppDbContext context)
		{
			_context = context;
			_context.Database.EnsureCreated();
		}

		#endregion

		#region Implementation of ITokenService

		/// <inheritdoc/>
		public async Task<Token> GetTokenAsync()
			=> await _context.Tokens.OrderBy(token => token.Id)
				.LastOrDefaultAsync() ?? new();

		/// <inheritdoc/>
		public async Task<Token> SaveTokenAsync(Token token)
		{
			_context.Tokens.RemoveRange(_context.Tokens);

			var createdToken = await _context.Tokens.AddAsync(token);

			await _context.SaveChangesAsync();

			return createdToken.Entity;
		}

		/// <inheritdoc/>
		public async Task<Token?> RefreshTokenAsync(string accessToken, string refreshToken)
		{
			var token = await GetTokenAsync();

			if (token != null)
			{
				token.AccessToken = accessToken;
				token.RefreshToken = refreshToken;
				token.LastRefreshDate = DateTime.UtcNow;

				_context.Tokens.Update(token ?? new());
				await _context.SaveChangesAsync();
			}

			return token;
		}

		#endregion
	}
}
