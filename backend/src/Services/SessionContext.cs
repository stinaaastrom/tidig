using backend.src.Models;

namespace backend.src.Services
{
	public class SessionContext
	{
		public required Guid UserId { get; set; }
		public required string LiuId { get; set; }
		public required Role Role { get; set; }
	}
}
