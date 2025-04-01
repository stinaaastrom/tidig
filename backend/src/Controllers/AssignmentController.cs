using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	[ApiController]
	public class AssignmentController(TrsDbContext db) : ControllerBase
	{
		[HttpPut("assignment")]
		public ActionResult UpdateAssignment(AssignmentEdit assignmentEdit)
		{
			var assignment = db
				.Assignments.Where(assignment => assignment.Id == assignmentEdit.AssignmentId)
				.Single();

			if (assignmentEdit.Activity != null)
				assignment.Activity = assignmentEdit.Activity;
			if (assignmentEdit.Name != null)
				assignment.Name = assignmentEdit.Name;
			if (assignmentEdit.StartDate != null)
				assignment.StartDate = (DateTime)assignmentEdit.StartDate;

			db.SaveChanges();

			return Ok();
		}

		[HttpPost("assignment")]
		public ActionResult CreateAssignment(AssignmentCreation assignmentCreation)
		{
			var liuIds = assignmentCreation.LiuIds ?? [];

			var matchedUsers = db.Users.Where(user => liuIds.Contains(user.LiU_ID)).ToList();

			db.Assignments.Add(
				new Assignment
				{
					Name = assignmentCreation.Name,
					Activity = assignmentCreation.Activity,
					StartDate = assignmentCreation.StartDate ?? DateTime.Today,
					Users = matchedUsers,
				}
			);
			db.SaveChanges();

			return Ok();
		}

		[HttpGet("assignments")]
		public ActionResult<List<Assignment>> GetAssignmentList()
		{
			return Ok(db.Assignments.ToList());
		}

		[HttpGet("assignment/{id}")]
		public ActionResult<Assignment> GetAssignment(int id)
		{
			var assignment = db.Assignments.Find(id);
			if (assignment == null)
			{
				return NotFound();
			}
			return Ok(assignment);
		}
	}
}
