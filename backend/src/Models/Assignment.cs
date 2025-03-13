using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class AssignmentCreation
	{
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public DateTime? StartDate { get; set; }
	}

	public class AssignmentEdit
	{
		public required string GroupId { get; set; }
		public string? Activity { get; set; }
		public string? Name { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
	}

	public class AssignmentView
	{
		public required string GroupId { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required string[] Members { get; set; }
		public required DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
	}

	public class AssignmentFetch
	{
		public required string GroupId { get; set; }
	}

	public class Assignment
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)] //TODO: Fix required properties for activity, name, startdate
		public int Id { get; set; } // FIXME: this need to be auto-incrementing!
		public required string GroupId { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }
	}
}
