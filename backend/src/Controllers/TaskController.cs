using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.Threading.Tasks;
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TaskController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpPut("task")]
		public async Task<ActionResult> UpdateTask(TaskEdit taskEdit)
		{
			Guid taskEditId = Guid.Parse(taskEdit.TaskId);
			if (taskEditId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db.Task.Where(task => task.Id == taskEditId).SingleAsync();

			if (taskEdit.Activity != null)
				task.Activity = taskEdit.Activity;
			if (taskEdit.Name != null)
				task.Name = taskEdit.Name;
			if (taskEdit.StartDate != null)
				task.StartDate = DateTime.Parse(taskEdit.StartDate);

			db.SaveChanges();

			return Ok();
		}

		[HttpPost("task/member")]
		public async Task<ActionResult> AddTaskMemebers(TaskMember taskMember)
		{
			Guid taskMemberId = Guid.Parse(taskMember.TaskId);
			if (taskMemberId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == taskMemberId)
				.SingleOrDefaultAsync();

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

		[HttpDelete("task/member")]
		public ActionResult RemoveTaskMemebers(TaskMember taskMember)
		{
			Guid taskMemberId = Guid.Parse(taskMember.TaskId);
			if (taskMemberId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == taskMemberId)
				.Single();

			if (task == null)
			{
				return BadRequest();
			}

			var user = db.User.Where(user => user.LiuId == taskMember.LiuId).SingleOrDefault();

			if (user == null || task.Users == null || !task.Users.Contains(user))
			{
				return BadRequest();
			}

			task.Users.Remove(user);

			db.SaveChanges();

			return Ok();
		}

		[HttpPost("task")]
		public ActionResult<TaskView> CreateTask(TaskCreation taskCreation)
		{
			var liuIds = taskCreation.LiuIds ?? [];

			var matchedUsers = db.User.Where(user => liuIds.Contains(user.LiuId)).ToList();

			DateTime startDate;
			if (taskCreation.StartDate != null)
			{
				startDate = DateTime.Parse(taskCreation.StartDate);
			}
			else
			{
				startDate = DateTime.Today;
			}

			var task = db.Task.Add(
				new Models.Task
				{
					Name = taskCreation.Name,
					Activity = taskCreation.Activity,
					StartDate = startDate,
					Users = matchedUsers,
				}
			);

			db.SaveChanges();

			return Ok(task.Entity.ToTaskView());
		}

		[HttpGet("tasks")]
		public ActionResult<List<TaskView>> GetTaskList(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.StartDateAsc,
			[FromQuery] string search = ""
		)
		{
			List<TaskView> taskViews = [];

			search = $"%{search}%";

			Console.WriteLine($"{page}, {pageSize}, {sortedBy}, {search}");

			int skip = (page - 1) * pageSize;
			int take = pageSize;

			var tasksQuery = db
				.Task.Include(task => task.Users)
				.Where(task => EF.Functions.Like(task.Name, search));

			switch (sortedBy)
			{
				case TaskSortedBy.NameAsc:
				{
					tasksQuery = tasksQuery.OrderBy(task => task.Name);
					break;
				}

				case TaskSortedBy.NameDesc:
				{
					tasksQuery = tasksQuery.OrderByDescending(task => task.Name);
					break;
				}

				case TaskSortedBy.ActivityAsc:
				{
					tasksQuery = tasksQuery.OrderBy(task => task.Activity);
					break;
				}

				case TaskSortedBy.ActivityDesc:
				{
					tasksQuery = tasksQuery.OrderByDescending(task => task.Activity);
					break;
				}

				case TaskSortedBy.StartDateAsc:
				{
					Console.WriteLine("StartDate");
					tasksQuery = tasksQuery.OrderBy(task => task.StartDate);
					break;
				}

				case TaskSortedBy.StartDateDesc:
				{
					Console.WriteLine("StartDate");
					tasksQuery = tasksQuery.OrderByDescending(task => task.StartDate);
					break;
				}

				case TaskSortedBy.EndDateAsc:
				{
					tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
					break;
				}

				case TaskSortedBy.EndDateDesc:
				{
					tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
					break;
				}

				default:
					return BadRequest();
			}

			tasksQuery = tasksQuery.Skip(skip).Take(take);
			var allTasks = tasksQuery.ToList();

			allTasks.ForEach(task =>
			{
				taskViews.Add(task.ToTaskView());
			});

			return Ok(taskViews);
		}

		[HttpGet("task/{id}")]
		public ActionResult<TaskView> GetTask(Guid id)
		{
			if (id == Guid.Empty)
			{
				return BadRequest();
			}

			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == id)
				.FirstOrDefault();

			if (task == null)
			{
				return NotFound();
			}

			Models.TaskStatus status;
			if (task.EndDate != null)
			{
				status = Models.TaskStatus.Archived;
			}
			else
			{
				status = Models.TaskStatus.Active;
			}

			List<UserView> userViews = [];

			task.Users.ToList()
				.ForEach(user =>
				{
					var userView = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId };
					userViews.Add(userView);
				});

			TaskView taskView = new TaskView
			{
				Id = task.Id.ToString(),
				Activity = task.Activity,
				Name = task.Name,
				Users = userViews,
				StartDate = task.StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
			};

			return Ok(task.ToTaskView());
		}

		[HttpPost("task/{id}/month")]
		public IActionResult GetTaskMonth(string id, [FromBody] TaskMonthMapping taskMonthMapping)
		{
			var userId = session.UserId;
			try
			{
				db.TaskMonthMappings.Add(
					new TaskMonthMapping
					{
						TaskId = id,
						Year = taskMonthMapping.Year,
						Month = taskMonthMapping.Month,
						UserId = userId.ToString(),
					}
				);
				db.SaveChanges();
				return Ok();
			}
			catch (DbUpdateException)
			{
				return Ok();
			}
		}

		[HttpDelete("task/{id}/month")]
		public IActionResult DeleteTaskMonth(
			string id,
			[FromBody] TaskMonthMapping taskMonthMapping
		)
		{
			var userId = session.UserId;

			var taskMonthMappingToDelete = db
				.TaskMonthMappings.Where(t =>
					t.TaskId == id
					&& t.Year == taskMonthMapping.Year
					&& t.Month == taskMonthMapping.Month
					&& t.UserId == userId.ToString()
				)
				.FirstOrDefault();

			if (taskMonthMappingToDelete != null)
			{
				db.TaskMonthMappings.Remove(taskMonthMappingToDelete);
				db.SaveChanges();
			}

			return Ok();
		}
	}
}
