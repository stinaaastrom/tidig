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

		public DbSet<Log> Logs => Set<Log>();
		public DbSet<Assignment> Assignments => Set<Assignment>();
		public DbSet<User> Users => Set<User>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>().HasMany(u => u.Assignments).WithMany(a => a.Users);
		}
	}

	// Entity model
	public class Log
	{
		[Key]
		public int? Id { get; set; }

		public int? Value { get; set; }
	}

	public class Log2
	{
		public int? Value { get; set; }
	}

	[Index(nameof(LiU_ID), IsUnique = true)]
	public class User
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		// Unique
		public required string LiU_ID { get; set; }
		public string AccessToken { get; set; } = ""; // TODO: is this a hack???
		public string RefreshToken { get; set; } = "";

		public ICollection<Assignment> Assignments { get; set; }
	}

	public class TimeReport
	{
		[Key, ForeignKey("User")]
		public required int UserId { get; set; }

		[Key, ForeignKey("Assignment")]
		public required int AssignmentId { get; set; }

		[Key]
		//TODO: Är `Da
		public DateTime day { get; set; }

		// TODO: ANVÄND `Duration` datatyp iställtet?
		public int hours { get; set; }
		public int minutes { get; set; }
	}

	public class Favourites
	{
		[Key, ForeignKey("User")]
		public required int UserId { get; set; }

		[Key, ForeignKey("Assignment")]
		public required int AssignmentId { get; set; }
	}

	public class Session
	{
		[Key]
		public required int Id { get; set; }

		[ForeignKey("User")]
		public required int UserId { get; set; }

		public required string SessionToken { get; set; }
		public required DateTime Expiry { get; set; }
	}
}
