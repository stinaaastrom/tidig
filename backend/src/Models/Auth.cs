using System.ComponentModel.DataAnnotations;

namespace backend.src.Models
{
	public class AuthRequest
	{
		[Required]
		public required string LoginUri { get; set; }
	}

	public class AuthResponse
	{
		[Required]
		public required Guid SessionId { get; set; }
	}

	public class SessionData
	{
		[Required]
		public required string LiuId { get; set; }

		[Required]
		public required string Role { get; set; }
	}
}
