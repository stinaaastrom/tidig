using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Text.Json.Serialization;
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
			// Many-to-many: User <-> Task
			modelBuilder.Entity<User>().HasMany(u => u.Task).WithMany(t => t.Users);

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
		}
	}

	[Index(nameof(LiuId), IsUnique = true)]
	public class User
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public string Id { get; set; } = Guid.NewGuid().ToString();

		public required string LiuId { get; set; }

		public ICollection<Task> Task { get; set; } = [];

		public ICollection<Time> Times { get; set; } = [];
	}

	public class TimeReport
	{
		[Key, ForeignKey("User")]
		public required string UserId { get; set; }

		[Key, ForeignKey("Task")]
		public required string TaskId { get; set; }

		[Key]
		public required DateTime Date { get; set; }

		public required int Minutes { get; set; }
	}

	public class Favourites
	{
		[Key, ForeignKey("User")]
		public required string UserId { get; set; }

		[Key, ForeignKey("Task")]
		public required string TaskId { get; set; }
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
		public required int UserId { get; set; }
		public virtual User User { get; set; }

		public required Role Role { get; set; }

		public DateTime Expiry { get; set; } = DateTime.Now.AddDays(7);

		// public string AccessToken { get; set; } = "";

		// public string RefreshToken { get; set; } = "";
	}
}
