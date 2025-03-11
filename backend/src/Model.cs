using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.src
{
	// Database context
	public class LogsDbContext : DbContext
	{
		public LogsDbContext(DbContextOptions<LogsDbContext> options)
			: base(options) { }

		public DbSet<Log> Logs => Set<Log>();
	}

	// Entity model
	public class Log
	{
		public int Id { get; set; }
		public int Value { get; set; }
	}

	public class Log2
	{
		public int Value { get; set; }
	}

	public class User
	{
		[Key]
		public required int Id { get; set; }

		// Unique
		public required string LiU_ID { get; set; }
		public string AccessToken { get; set; } = ""; // TODO: is this a hack???
		public string RefreshToken { get; set; } = "";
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

	public class Assignment
	{
		[Key]
		public required int Id { get; set; }
		public required string GroupId { get; set; }
		public required string Activity { get; set; }
		public required string ProjectName { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }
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
