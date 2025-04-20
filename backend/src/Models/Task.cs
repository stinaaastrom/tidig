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
		StatusAsc,
		StatusDesc,
		FavouriteAsc,
		UsersAsc,
		UsersDesc,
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
		public Guid Id { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }

		// Navigation property to represent the many-to-many relationship
		public ICollection<TaskMember> TaskMembers { get; set; } = new List<TaskMember>();
		public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();

		public TaskViewAdmin ToTaskViewAdmin()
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

			TaskMembers
				.ToList()
				.ForEach(user =>
				{
					var userView = new UserView
					{
						Id = user.UserId.ToString(),
						LiuId = user.User.LiuId,
					}; //TODO: Fix placeholder for liuid.
					userViews.Add(userView);
				});

			var taskView = new TaskViewAdmin
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Users = userViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return taskView;
		}

		public ICollection<Time> Times { get; set; } = [];

		public TaskView ToTaskView(bool isFavourite)
		{
			TaskStatus status = EndDate != null ? TaskStatus.Archived : TaskStatus.Active;

			List<UserView> userViews = new List<UserView>();

			TaskMembers
				?.ToList()
				.ForEach(user =>
				{
					if (user?.User != null)
					{
						var userView = new UserView
						{
							Id = user.UserId.ToString(),
							LiuId = user.User.LiuId,
						};
						userViews.Add(userView);
					}
				});

			var taskView = new TaskView
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Users = userViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status,
				IsFavourite = isFavourite,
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
			//List<TimeView> timeViews = Times.Select(t => t.toView()).ToList();
			//Står att detta ska funka lika bra, kke mer cleant, TODO om jag hinner, test att byta ut.


			var taskMonthView = new TaskMonthView
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Times = timeViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return taskMonthView;
		}
	}

	// TODO: Divide into view and db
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
