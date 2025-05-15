using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class TimeView
	{
		[Required]
		public required string Id { get; set; }

		[Required]
		public required string UserId { get; set; }

		[Required]
		public required string TaskId { get; set; }

		[Required]
		public required DateTime Date { get; set; }

		[Required(AllowEmptyStrings = true)]
		public required string Minutes { get; set; }
	}

	public class TimeDataMonth
	{
		[Required]
		public required string UserId { get; set; }

		public string? TaskId { get; set; }

		[Required]
		public required int TotalTimeHours { get; set; }

		[Required]
		public required int TotalTimeMinutes { get; set; }

		[Required]
		public required int Year { get; set; }

		[Required]
		public required int Month { get; set; }
	}

	public class AdminViewTimeData
	{
		public string? TaskId { get; set; }

		[Required]
		public required int Year { get; set; }

		public required int? Month { get; set; }

		[Required]
		public required int TotalTimeHours { get; set; }

		[Required]
		public required int TotalTimeMinutes { get; set; }
	}
}
