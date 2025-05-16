using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class FavouriteCreation
	{
		[Key]
		public required Guid TaskId { get; set; }
	}

	public class UserView
	{
		[Required]
		public required Guid Id { get; set; }

		[Required]
		public required string LiuId { get; set; }

		[Required]
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; }


		[Required]
		public required int EmploymentPercentage { get; set; }

		[Required]
		public required string Email { get; set; }
	}

	public class UserEdit
	{
		public required Guid Id { get; set; }
		public string? LiuId { get; set; }
		public string? Name { get; set; }
		public string? Email { get; set; }
		public int? EmploymentPercentage { get; set; }
		public DateTime? StartDate { get; set; }
	}
}
