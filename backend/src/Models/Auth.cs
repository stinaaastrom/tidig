using System.ComponentModel.DataAnnotations;

namespace backend.src.Models
{
	public class AuthRequest
	{
		[Required]
		public required string LoginUri { get; set; }
	}
}
