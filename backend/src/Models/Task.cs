using System.ComponentModel.DataAnnotations;

namespace backend.src.Models
{
	public class TaskCreation
	{
		[Required(AllowEmptyStrings = true)]
		public string? Activity { get; set; }

		[Required]
		public required string Name { get; set; }
		public string? StartDate { get; set; }
		public List<string>? LiuIds { get; set; }
	}

	public class TaskEdit
	{
		[Required]
		public required string TaskId { get; set; }
		public string? Activity { get; set; }
		public string? Name { get; set; }
		public string? StartDate { get; set; }
		public string? EndDate { get; set; }
	}

	public class TaskMemberCreation
	{
		public required Guid TaskId { get; set; }
		public required string LiuId { get; set; }
	}

	public class TaskMember
	{
		[Required]
		public required Guid TaskId { get; set; }
		public Task Task { get; set; } = null!;
		public required Guid UserId { get; set; }
		public User User { get; set; } = null!;
	}

	public enum TaskStatus
	{
		Active,
		Archived,
	}

	public enum TaskFilteredBy
	{
		All,
		Active,
		Archived,
	}

	public enum TaskSortedBy
	{
		NameAsc,
		NameDesc,
		ActivityAsc,
		ActivityDesc,
		StartDateAsc,
		StartDateDesc,
		EndDateAsc,
		EndDateDesc,
		StatusAsc,
		StatusDesc,
		FavouriteAsc,
		UsersAsc,
		UsersDesc,
	}

	public class TaskView
	{
		[Required]
		public required string Id { get; set; }

		[Required]
		public required string Activity { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required List<UserView> Users { get; set; }

		[Required]
		public required string StartDate { get; set; }

		[Required(AllowEmptyStrings = true)]
		public required string EndDate { get; set; }

		[Required]
		public required TaskStatus Status { get; set; }

		[Required]
		public required bool IsFavourite { get; set; }
	}

	public class TaskViewAdmin
	{
		[Required]
		public required string Id { get; set; }

		[Required]
		public required string Activity { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required List<UserView> Users { get; set; }

		[Required]
		public required string StartDate { get; set; }

		[Required]
		public required TaskStatus Status { get; set; }
	}

	public class TaskMonthView
	{
		[Required]
		public required string Id { get; set; }

		[Required]
		public required string Activity { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required List<TimeView> Times { get; set; }

		[Required]
		public required string StartDate { get; set; }

		[Required]
		public required TaskStatus Status { get; set; }

		[Required]
		public required bool IsFavourite { get; set; }
	}

	public class TaskMonthRequest
	{
		[Required]
		public required string TaskId { get; set; }

		[Required]
		public required int Year { get; set; }

		[Required]
		public required int Month { get; set; }
	}

	public class CopyMonthRequest
	{
		[Required]
		public required int Year { get; set; }

		[Required]
		public required int Month { get; set; }
	}

	public class TaskMonthAdminData
	{
		[Required]
		public Guid TaskId { get; set; }

		[Required]
		public required string Activity { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required DateTime StartDate { get; set; }

		[Required]
		public DateTime? EndDate { get; set; }

		[Required]
		public required List<AdminViewTimeData> TimeData { get; set; } = new();
	}
}
