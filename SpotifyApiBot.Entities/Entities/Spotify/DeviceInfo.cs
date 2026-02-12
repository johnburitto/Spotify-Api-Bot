using SpotifyApiBot.Entities.Enums;
using Newtonsoft.Json;

namespace SpotifyApiBot.Entities.Entities.Spotify
{
	/// <summary>
	/// Holds information about device.
	/// </summary>
	public class DeviceInfo
	{
		/// <summary>
		/// Device id.
		/// </summary>
		public string? Id { get; set; }

		/// <summary>
		/// Is active.
		/// </summary>
		[JsonProperty("is_active")]
		public bool IsActive { get; set; }

		/// <summary>
		/// Is private session.
		/// </summary>
		[JsonProperty("is_private_session")]
		public bool IsPrivateSession { get; set; }

		/// <summary>
		/// Is restricted.
		/// </summary>
		[JsonProperty("is_restricted")]
		public bool IsRestricted { get; set; }

		/// <summary>
		/// Device name.
		/// </summary>
		public string? Name { get; set; }

		/// <summary>
		/// Is supports volume.
		/// </summary>
		[JsonProperty("supports_volume")]
		public bool IsSupportsVolume { get; set; }

		/// <summary>
		/// Device type.
		/// </summary>
		public DeviceType Type { get; set; }

		/// <summary>
		/// Volume percent.
		/// </summary>
		[JsonProperty("volume_percent")]
		public int VolumePercent { get; set; }
	}
}
