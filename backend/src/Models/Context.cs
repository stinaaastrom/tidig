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

		public DbSet<Task> Task => Set<Task>();

		public DbSet<User> User => Set<User>();
		public DbSet<Session> Session => Set<Session>();

		public DbSet<Time> Time => Set<Time>();

		public DbSet<TaskMonthMapping> TaskMonthMappings => Set<TaskMonthMapping>();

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

			// Composite key for TimeReport
			modelBuilder
				.Entity<TimeReport>()
				.HasKey(tr => new
				{
					tr.UserId,
					tr.TaskId,
					tr.Date,
				});
		}
	}

	[Index(nameof(LiuId), IsUnique = true)]
	public class User
	{
		[Key]
		public Guid Id { get; set; }

		public required string LiuId { get; set; }

		public string Name { get; set; } = "no name given";
		public string EmploymentRate { get; set; } = "unknown";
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
				EmploymentRate = EmploymentRate,
			};
		}
	}

	public class UserView
	{
		[Required]
		public required Guid Id { get; set; }

		[Required]
		public required string LiuId { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required string EmploymentRate { get; set; }
	}

	public class UserEdit
	{
		public required Guid Id { get; set; }
		public string? LiuId { get; set; }
		public string? Name { get; set; }
		public string? EmploymentRate { get; set; }
	}

	public class UserCreation
	{
		public required string LiuId { get; set; }
		public string? Name { get; set; }
		public string? EmploymentRate { get; set; }
	}

	public class TimeReport
	{
		[Key]
		public required string UserId { get; set; }

		[Key]
		public required string TaskId { get; set; }

		[Key]
		public required DateTime Date { get; set; }

		public required int Minutes { get; set; }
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

	public class FavouriteCreation
	{
		[Key]
		public required Guid TaskId { get; set; }
	}

	public enum Role
	{
		[Description("user")]
		User,

		[Description("admin")]
		Admin,
	}

	public class Session
	{
		[Key]
		public Guid Id { get; set; }

		[ForeignKey("User")]
		public required Guid UserId { get; set; }
		public virtual User User { get; set; } = null!;

		public required Role Role { get; set; }

		public DateTime Expiry { get; set; } = DateTime.Now.AddDays(7);
	}
}
