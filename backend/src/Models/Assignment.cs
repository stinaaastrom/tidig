using System.ComponentModel.DataAnnotations;

namespace backend.src.Models
{
	public class AssignmentCreation
	{
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public DateTime? StartDate { get; set; }
	}

	public class Assignment
	{
		[Key]
		public required int Id { get; set; }
		public required string GroupId { get; set; }
		public required string Activity { get; set; }
		public required string Name { get; set; }
		public required DateTime StartDate { get; set; } // What data type for date?
		public DateTime? EndDate { get; set; }
	}
}
