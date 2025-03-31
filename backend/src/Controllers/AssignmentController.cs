using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	[ApiController]
	[Route("")]
	public class AssignmentController(TrsDbContext db) : ControllerBase
	{
		[HttpPost("assignment")]
		public ActionResult CreateAssignment(AssignmentCreation assignmentCreation)
		{
			db.Assignments.Add(
				new Assignment
				{
					Name = assignmentCreation.Name,
					GroupId = "test-blabla",
					Activity = assignmentCreation.Activity,
					StartDate = assignmentCreation.StartDate ?? DateTime.Today,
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
