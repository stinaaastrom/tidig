using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class TaskCreation
	{
		[Required]
		public required string Activity { get; set; }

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

	public class TaskMember
	{
		[Required]
		public required string TaskId { get; set; }

		[Required]
		public required string LiuId { get; set; }
	}

	public enum TaskStatus
	{
		Active, // TODO: Maybe active = "active"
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
	}

	public class UserView
	{
		[Required]
		public required string Id { get; set; }

		[Required]
		public required string LiuId { get; set; }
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

		[Required]
		public required TaskStatus Status { get; set; }
	}

	// I want for this to be like taskView but with times instead of users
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
	}

	public class Task
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)] //TODO: Fix required properties for activity, name, startdate
		public string Id { get; set; } = Guid.NewGuid().ToString();
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }

		// Navigation property to represent the many-to-many relationship
		public ICollection<User> Users { get; set; } = [];

		public ICollection<Time> Times { get; set; } = [];

		public TaskView ToTaskView()
		{
			TaskStatus status;
			if (EndDate != null)
			{
				status = TaskStatus.Archived;
			}
			else
			{
				status = TaskStatus.Active;
			}

			List<UserView> userViews = [];

			Users
				.ToList()
				.ForEach(user =>
				{
					var userView = new UserView { Id = user.Id, LiuId = user.LiuId };
					userViews.Add(userView);
				});

			var taskView = new TaskView
			{
				Id = Id,
				Activity = Activity,
				Name = Name,
				Users = userViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return taskView;
		}

		public TaskMonthView ToTaskMonthView()
		{
			TaskStatus status;
			if (EndDate != null)
			{
				status = TaskStatus.Archived;
			}
			else
			{
				status = TaskStatus.Active;
			}

			List<TimeView> timeViews = [];

			Times
				.ToList()
				.ForEach(time =>
				{
					timeViews.Add(time.toView());
				});

			var taskMonthView = new TaskMonthView
			{
				Id = Id,
				Activity = Activity,
				Name = Name,
				Times = timeViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return taskMonthView;
		}
	}

	public class TaskMonthMapping
	{
		[Required]
		public required string TaskId { get; set; }

		[Required]
		public required string UserId { get; set; }

		[Required]
		public required int Month { get; set; }

		[Required]
		public required int Year { get; set; }

		// Navigation properties
		public Task Task { get; set; } = null!;
		public User User { get; set; } = null!;
	}
}
