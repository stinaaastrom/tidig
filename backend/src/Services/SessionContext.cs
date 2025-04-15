using backend.src.Models;

public class SessionContext
{
	public required Guid UserId { get; set; }
	public required string LiuId { get; set; }
	public required Role Role { get; set; }
}
