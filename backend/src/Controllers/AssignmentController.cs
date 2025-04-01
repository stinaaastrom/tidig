using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	[ApiController]
	public class AssignmentController(TrsDbContext db) : ControllerBase
	{
		// [HttpPut("assignment")]
		// public ActionResult UpdateAssignment(AssignmentEdit assignmentEdit)
		// {
		// 	// var assignment = db
		// 	// 	.Assignments.Where(assignment => assignment.GroupId == assignmentEdit.GroupId)
		// 	// 	.Single();

		// 	assignment.Activity = assignmentEdit.Activity ?? assignment.Activity;
		// 	assignment.Name = assignmentEdit.Name ?? assignment.Name;
		// 	assignment.StartDate = assignmentEdit.StartDate ?? assignment.StartDate;
		// 	assignment.EndDate = assignmentEdit.EndDate ?? assignment.EndDate;

		// 	db.SaveChanges();

		// 	return Ok();
		// }

		/*
		Get all users with LIU_ID "samak" or "axebe", put them into Users of the new assignment.
		*/
		[HttpPost("assignment")]
		public ActionResult CreateAssignment(AssignmentCreation assignmentCreation)
		{
			var matchedUsers = db
				.Users.Where(user => user.LiU_ID == "samak" || user.LiU_ID == "axebe")
				.ToList();

			db.Assignments.Add(
				new Assignment
				{
					Name = assignmentCreation.Name,
					// GroupId = "test-blabla",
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
