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

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>().HasMany(u => u.Task).WithMany(a => a.Users);
		}
	}

	[Index(nameof(LiuId), IsUnique = true)]
	public class User
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		public required string LiuId { get; set; }

		public ICollection<Task> Task { get; set; }
	}

	public class TimeReport
	{
		[Key, ForeignKey("User")]
		public required int UserId { get; set; }

		[Key, ForeignKey("Task")]
		public required int TaskId { get; set; }

		[Key]
		public required DateTime Date { get; set; }

		public required int Minutes { get; set; }
	}

	public class Favourites
	{
		[Key, ForeignKey("User")]
		public required int UserId { get; set; }

		[Key, ForeignKey("Task")]
		public required int TaskId { get; set; }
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
