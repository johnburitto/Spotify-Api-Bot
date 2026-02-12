using SpotifyApiBot.Entities.Entities;

using Microsoft.AspNetCore.Mvc;

namespace SpotifyApiBot.Webhook.Controllers
{
	/// <summary>
	/// Process auth UI requests.
	/// </summary>
	public class AuthUIController : Controller
	{
		/// <summary>
		/// Sends token response to Telegram API.
		/// </summary>
		/// <param name="tokenResponse">Token response</param>
		/// <returns>Success view.</returns>
		[HttpGet]
		public IActionResult Index([FromQuery] bool isAdmin)
		{
			return View(isAdmin);
		}

		/// <summary>
		/// Entry point of auth UI.
		/// </summary>
		/// <returns>Entry point view.</returns>
		[HttpGet]
		public IActionResult EntryPoint()
		{
			return View();
		}
	}
}
