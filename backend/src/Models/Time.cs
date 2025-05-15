using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class Time
	{
		[Required]
		public required Guid UserId { get; set; }

		[Required]
		public required Guid TaskId { get; set; }

		[Required]
		[Column(TypeName = "date")]
		public required DateTime Date { get; set; }

		[Required]
		public required int Minutes { get; set; }

		// Navigation properties
		public User User { get; set; } = null!;
		public Task Task { get; set; } = null!;

		public TimeView ToView()
		{
			return new TimeView
			{
				Id = $"{Date:yyyy-MM-dd}-{UserId}-{TaskId}",
				UserId = UserId.ToString(),
				TaskId = TaskId.ToString(),
				Date = Date,
				Minutes = ConvertMinutesToTime(Minutes),
			};
		}

		private string ConvertMinutesToTime(int minutes)
		{
			if (minutes == 0)
			{
				return "";
			}

			int hours = minutes / 60;
			int remainingMinutes = minutes % 60;
			return string.Format("{0:D2}:{1:D2}", hours, remainingMinutes);
		}
	}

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
