using System.ComponentModel.DataAnnotations;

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
		StatusAsc,
		StatusDesc,
		FavouriteAsc,
		UsersAsc,
		UsersDesc,
	}

	public class UserTaskReport
	{
		[Required]
		public required UserView User { get; set; }

		[Required]
		public required List<ReportRow<TaskView>> TaskReports { get; set; }
	}

	public class TaskUserReport
	{
		[Required]
		public required TaskView Task { get; set; }

		[Required]
		public required List<ReportRow<UserView>> UserReports { get; set; }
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

	public class Task
	{
		[Key]
		public Guid Id { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public DateTime StartDate { get; set; } = DateTime.Now;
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
						Id = user.UserId,
						LiuId = user.User.LiuId,
						Name = user.User.Name,
						EmploymentPercentage = user.User.EmploymentPercentage,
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
							Id = user.UserId,
							LiuId = user.User.LiuId,
							Name = user.User.Name,
							EmploymentPercentage = user.User.EmploymentPercentage,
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

		public TaskMonthView ToTaskMonthView(bool isFavourite)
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
				IsFavourite = isFavourite,
			};

			return taskMonthView;
		}
	}

	public class TaskMonthMapping
	{
		[Required]
		public required Guid TaskId { get; set; }

		[Required]
		public required Guid UserId { get; set; }

		[Required]
		public required int Month { get; set; }

		[Required]
		public required int Year { get; set; }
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
