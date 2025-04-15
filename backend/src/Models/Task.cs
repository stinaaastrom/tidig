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
		public required int TaskId { get; set; }
		public string? Activity { get; set; }
		public string? Name { get; set; }
		public string? StartDate { get; set; }
		public string? EndDate { get; set; }
	}

	public class TaskMember
	{
		[Required]
		public required int TaskId { get; set; }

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
		public required int Id { get; set; }

		[Required]
		public required string LiuId { get; set; }
	}

	public class TaskView
	{
		[Required]
		public required int Id { get; set; }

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

	public class Task
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)] //TODO: Fix required properties for activity, name, startdate
		public int Id { get; set; } // FIXME: this need to be auto-incrementing!
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }

		// Navigation property to represent the many-to-many relationship
		public ICollection<User> Users { get; set; } = [];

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
	}
}
