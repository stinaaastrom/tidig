using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
		public required Role Role { get; set; }

		[Required]
		public required string Name { get; set; }
	}

	public enum Role
	{
		User,
		Admin,
	}

	public class Session
	{
		[Key]
		public Guid Id { get; set; }

		[ForeignKey("User")]
		public required Guid UserId { get; set; }
		public virtual User User { get; set; } = null!;

		public required Role Role { get; set; }

		public required DateTimeOffset ExpiresOn { get; set; }
	}
}
