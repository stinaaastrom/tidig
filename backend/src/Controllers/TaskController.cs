using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TaskController(TrsDbContext db) : ControllerBase
	{
		[HttpPut("task")]
		public ActionResult UpdateTask(TaskEdit taskEdit)
		{
			var task = db.Task.Where(task => task.Id == taskEdit.TaskId).Single();

			if (taskEdit.Activity != null)
				task.Activity = taskEdit.Activity;
			if (taskEdit.Name != null)
				task.Name = taskEdit.Name;
			if (taskEdit.StartDate != null)
				task.StartDate = (DateTime)taskEdit.StartDate;

			db.SaveChanges();

			return Ok();
		}

		[HttpPut("task/add-member")]
		public ActionResult AddTaskMemebers(TaskMember taskMember)
		{
			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == taskMember.TaskId)
				.Single();

			if (task == null)
			{
				return BadRequest();
			}

			var user = db.User.Where(user => user.LiuId == taskMember.LiuId).SingleOrDefault();

			if (user == null)
			{
				return BadRequest();
			}
			if (task.Users == null)
			{
				return BadRequest();
			}

			foreach (User user1 in task.Users)
			{
				Console.WriteLine(user1.LiuId);
			}

			if (task.Users.Contains(user))
			{
				return BadRequest();
			}

			task.Users.Add(user);

			db.SaveChanges();

			return Ok();
		}

		[HttpPut("task/remove-member")]
		public ActionResult RemoveTaskMemebers(TaskMember taskMember)
		{
			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == taskMember.TaskId)
				.Single();

			Console.WriteLine(task.Users.ToString());

			if (task == null)
			{
				return BadRequest();
			}

			var user = db.User.Where(user => user.LiuId == taskMember.LiuId).SingleOrDefault();

			if (user == null)
			{
				return BadRequest();
			}
			if (task.Users == null)
			{
				return BadRequest();
			}
			if (!task.Users.Contains(user))
			{
				return BadRequest();
			}

			task.Users.Remove(user);

			db.SaveChanges();

			return Ok();
		}

		[HttpPost("task")]
		public ActionResult CreateTask(TaskCreation taskCreation)
		{
			var liuIds = taskCreation.LiuIds ?? [];

			var matchedUsers = db.User.Where(user => liuIds.Contains(user.LiuId)).ToList();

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
		public ActionResult<List<TaskView>> GetTaskList()
		{
			List<TaskView> taskViews = new List<TaskView>();

			foreach (Task task in db.Task.ToList())
			{
				var matchedUsers = db
					.User.Where(user => user.Task.Any(t => t.Id == task.Id))
					.Select(user => user.LiuId)
					.ToList();

				TaskStatus status;
				if (task.EndDate != null)
				{
					status = TaskStatus.archived;
				}
				else
				{
					status = TaskStatus.active;
				}

				TaskView taskView = new TaskView
				{
					Id = task.Id,
					Activity = task.Activity,
					Name = task.Name,
					Members = [.. matchedUsers],
					StartDate = task.StartDate,
					Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
				};

				taskViews.Add(taskView);
			}

			return Ok(taskViews);
		}

		[HttpGet("task/{id}")]
		public ActionResult<Task> GetTask(int id)
		{
			var task = db.Task.Find(id);

			if (task == null)
			{
				return NotFound();
			}

			var matchedUsers = db
				.User.Where(user => user.Task.Any(t => t.Id == id))
				.Select(user => user.LiuId)
				.ToList();

			TaskStatus status;
			if (task.EndDate != null)
			{
				status = TaskStatus.archived;
			}
			else
			{
				status = TaskStatus.active;
			}

			TaskView taskView = new TaskView
			{
				Id = task.Id,
				Activity = task.Activity,
				Name = task.Name,
				Members = [.. matchedUsers],
				StartDate = task.StartDate,
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return Ok(taskView);
		}
	}
}
