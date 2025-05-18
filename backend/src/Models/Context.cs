using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.src.Models
{
	// Database context
	public class TrsDbContext : DbContext
	{
		public TrsDbContext(DbContextOptions<TrsDbContext> options)
			: base(options) { }

		public DbSet<Task> Tasks => Set<Task>();

		public DbSet<User> Users => Set<User>();
		public DbSet<Session> Sessions => Set<Session>();

		public DbSet<Time> Times => Set<Time>();

		public DbSet<TaskMonthMapping> TaskMonthMappings => Set<TaskMonthMapping>();

		public DbSet<TaskMember> TaskMembers => Set<TaskMember>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Configure UserTask relationship
			modelBuilder.Entity<TaskMember>().HasKey(ut => new { ut.UserId, ut.TaskId });

			modelBuilder
				.Entity<TaskMember>()
				.HasOne(tm => tm.User)
				.WithMany(u => u.TaskMembers)
				.HasForeignKey(ut => ut.UserId);

			modelBuilder
				.Entity<TaskMember>()
				.HasOne(tm => tm.Task)
				.WithMany(t => t.TaskMembers)
				.HasForeignKey(ut => ut.TaskId);

			// Configure Favourite relationship
			modelBuilder.Entity<Favourite>().HasKey(f => new { f.UserId, f.TaskId });

			modelBuilder
				.Entity<Favourite>()
				.HasOne(f => f.User)
				.WithMany(u => u.Favourites)
				.HasForeignKey(f => f.UserId);

			modelBuilder
				.Entity<Favourite>()
				.HasOne(f => f.Task)
				.WithMany(t => t.Favourites)
				.HasForeignKey(f => f.TaskId);

			// Time report relation
			// Composite key for Time
			modelBuilder
				.Entity<Time>()
				.HasKey(t => new
				{
					t.UserId,
					t.TaskId,
					t.Date,
				});

			modelBuilder.Entity<Time>().HasIndex(t => t.UserId);
			modelBuilder.Entity<Time>().HasIndex(t => t.TaskId);
			modelBuilder.Entity<Time>().HasIndex(t => t.Date);

			// Column type for Date
			modelBuilder.Entity<Time>().Property(t => t.Date).HasColumnType("date");

			// Time <-> User (many-to-one)
			modelBuilder
				.Entity<Time>()
				.HasOne(t => t.User)
				.WithMany(u => u.Times)
				.HasForeignKey(t => t.UserId);

			// Time <-> Task (many-to-one)
			modelBuilder
				.Entity<Time>()
				.HasOne(t => t.Task)
				.WithMany(tk => tk.Times)
				.HasForeignKey(t => t.TaskId);

			modelBuilder
				.Entity<TaskMonthMapping>()
				.HasKey(t => new
				{
					t.TaskId,
					t.UserId,
					t.Month,
					t.Year,
				});
		}
	}

	public class Session
	{
		[Key]
		public Guid Id { get; set; }

		[ForeignKey("User")]
		public required Guid UserId { get; set; }
		public virtual User User { get; set; } = null!;

		public required Role Role { get; set; }

		public required DateTimeOffset ExpiresOn { get; set; }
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
					userViews.Add(user.User.ToUserView());
				});

			var taskView = new TaskView
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Users = userViews,
				// TODO: Fix placeholder here
				IsFavourite = false,
				IsMember = false,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				EndDate = EndDate?.ToString("yyyy-MM-dd") ?? "",
				Status = status,
			};

			return taskView;
		}

		public TaskView ToTaskView(bool isFavourite, bool isMember)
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
						userViews.Add(user.User.ToUserView());
					}
				});

			var taskView = new TaskView
			{
				Id = Id.ToString(),
				Activity = Activity,
				Name = Name,
				Users = userViews,
				StartDate = StartDate.ToString("yyyy-MM-dd"),
				EndDate = EndDate?.ToString("yyyy-MM-dd") ?? "",
				Status = status,
				IsFavourite = isFavourite,
				IsMember = isMember,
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

	[Index(nameof(LiuId), IsUnique = true)]
	[Index(nameof(AccountId), IsUnique = true)]
	public class User
	{
		[Key]
		public Guid Id { get; set; }

		public required string AccountId { get; set; }

		public required string LiuId { get; set; }

		public string Email { get; set; } = "no email given";
		public string Name { get; set; } = "no name given";

		public DateTime StartDate { get; set; }

		[Range(0, 100)]
		public int EmploymentPercentage { get; set; } = 100;

		public ICollection<TaskMember> TaskMembers { get; set; } = new List<TaskMember>();
		public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
		public ICollection<Time> Times { get; set; } = [];

		public ICollection<TaskMonthMapping> TaskMonthMappings { get; set; } = [];

		public UserView ToUserView()
		{
			return new UserView
			{
				Id = Id,
				LiuId = LiuId,
				Name = Name,
				EmploymentPercentage = EmploymentPercentage,
				Email = Email,
				StartDate = StartDate,
			};
		}
	}

	public class TaskMember
	{
		[Required]
		public required Guid TaskId { get; set; }
		public Task Task { get; set; } = null!;
		public required Guid UserId { get; set; }
		public User User { get; set; } = null!;
	}

	public class Favourite
	{
		[Key]
		public required Guid UserId { get; set; }
		public User User { get; set; } = null!;

		[Key]
		public required Guid TaskId { get; set; }
		public Task Task { get; set; } = null!;
	}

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
}
