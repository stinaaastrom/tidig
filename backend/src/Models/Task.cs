using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class TaskCreation
	{
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public DateTime? StartDate { get; set; }
		public List<string>? LiuIds { get; set; }
	}

	public class TaskEdit
	{
		public required int TaskId { get; set; }
		public string? Activity { get; set; }
		public string? Name { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
	}


	public class TaskMember
	{
		public required int TaskId { get; set; }
		public required string LiuId { get; set; }
	}

	public enum TaskStatus
	{
		active, // TODO: Maybe active = "active"
		archived,
	}

	public class TaskView
	{
		public required int Id { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required string[] Members { get; set; }
		public required DateTime StartDate { get; set; }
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
		public ICollection<User> Users { get; set; } = new List<User>();
	}
}
