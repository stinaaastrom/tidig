using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	[ApiController]
	public class TaskController(TrsDbContext db) : ControllerBase
	{
		[HttpPut("task")]
		public ActionResult UpdateTask(TaskEdit taskEdit)
		{
			var task = db
				.Task.Where(task => task.Id == taskEdit.TaskId)
				.Single();

			if (taskEdit.Activity != null)
				task.Activity = taskEdit.Activity;
			if (taskEdit.Name != null)
				task.Name = taskEdit.Name;
			if (taskEdit.StartDate != null)
				task.StartDate = (DateTime)taskEdit.StartDate;

			db.SaveChanges();

			return Ok();
		}

		[HttpPost("task")]
		public ActionResult CreateTask(TaskCreation taskCreation)
		{
			var liuIds = taskCreation.LiuIds ?? [];

			var matchedUsers = db.User.Where(user => liuIds.Contains(user.LiU_ID)).ToList();

			db.Task.Add(
				new Task
				{
					Name = taskCreation.Name,
					Activity = taskCreation.Activity,
					StartDate = taskCreation.StartDate ?? DateTime.Today,
					Users = matchedUsers,
				}
			);
			db.SaveChanges();

			return Ok();
		}

		[HttpGet("tasks")]
		public ActionResult<List<Task>> GetTaskList()
		{
			return Ok(db.Task.ToList());
		}

		[HttpGet("task/{id}")]
		public ActionResult<Task> GetTask(int id)
		{
			var task = db.Task.Find(id);
			if (task == null)
			{
				return NotFound();
			}
			return Ok(task);
		}
	}
}
