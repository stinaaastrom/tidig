using System.ComponentModel.DataAnnotations;

namespace backend.src.Models
{
	public class TaskCreation
	{
		public required string Activity { get; set; }

		public required string Name { get; set; }
		public string? StartDate { get; set; }
		public List<string>? LiuIds { get; set; }
	}

	public class TaskEdit
	{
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
		public required string Id { get; set; }

		public required string LiuId { get; set; }
	}

	public class TaskView
	{
		public required string Id { get; set; }

		public required string Activity { get; set; }

		public required string Name { get; set; }

		public required List<UserView> Users { get; set; }

		public required string StartDate { get; set; }

		public required TaskStatus Status { get; set; }

		public required bool IsFavourite { get; set; }
	}

	public class TaskViewAdmin
	{
		public required string Id { get; set; }

		public required string Activity { get; set; }

		public required string Name { get; set; }

		public required List<UserView> Users { get; set; }

		public required string StartDate { get; set; }

		public required TaskStatus Status { get; set; }
	}

	public class TaskMonthView
	{
		public required string Id { get; set; }

		public required string Activity { get; set; }

		public required string Name { get; set; }

		public required List<TimeView> Times { get; set; }

		public required string StartDate { get; set; }

		public required TaskStatus Status { get; set; }
	}

	public class Task
	{
		[Key]
		public Guid Id { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }

		public ICollection<TaskMember> TaskMembers { get; set; } = new List<TaskMember>();
		public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();

		public ICollection<Time> Times { get; set; } = [];

		public ICollection<TaskMonthMapping> TaskMonthMappings { get; set; } = [];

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
			List<UserView> userViews = new List<UserView>();

			TaskMembers
				?.ToList()
				.ForEach(user =>
				{
					var userView = new UserView
					{
						Id = user.UserId.ToString(),
						LiuId = user.User.LiuId,
					};
					userViews.Add(userView);
				});

			var taskView = new TaskView
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Users = userViews,
				// TODO: Fix placeholder here
				IsFavourite = true,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				Status = status,
			};

			return taskView;
		}

		public TaskView ToTaskView(bool isFavourite)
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
			List<TimeView> timeViews = new List<TimeView>();

			Times
				?.ToList()
				.ForEach(time =>
				{
					timeViews.Add(time.ToView());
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
				Status = status,
			};

			return taskMonthView;
		}
	}

	// TODO: Divide into view and db.
	// Jakob: Not needed, this is only for the database.
	public class TaskMonthMapping
	{
		public required Guid TaskId { get; set; }

		public required Guid UserId { get; set; }

		public required int Month { get; set; }

		public required int Year { get; set; }
	}

	public class TaskMonthRequest
	{
		public required string TaskId { get; set; }

		public required int Year { get; set; }

		public required int Month { get; set; }
	}

	public class CopyMonthRequest
	{
		public required int Year { get; set; }

		public required int Month { get; set; }
	}

	public class TaskMonthAdminData
	{
		public Guid TaskId { get; set; }

		public required string Activity { get; set; }

		public required string Name { get; set; }

		public required DateTime StartDate { get; set; }

		public DateTime? EndDate { get; set; }

		public required List<AdminViewTimeData> TimeData { get; set; } = new();
	}
}
