using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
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
		public ActionResult AddTaskMemebers(TaskMemberCreation taskMember)
		{
			if (taskMember.TaskId <= Guid.Empty || string.IsNullOrEmpty(taskMember.LiuId))
			{
				Console.WriteLine("Invalid task member data.");
				Console.WriteLine(taskMember.TaskId);
				return BadRequest("Invalid task member data.");
			}

			Console.WriteLine("AddTaskMemebers");
			var task = db
				.Task.Include(task => task.Users)
				.ThenInclude(tm => tm.User)
				.Where(task => task.Id == taskMember.TaskId)
				.Single();
			Console.WriteLine("TaskId: " + taskMember.TaskId);

			if (task == null)
			{
				return BadRequest();
			}

			var user = db
				.User.Where(user => user.LiuId == taskMember.LiuId)
				.Select(user => user.Id)
				.SingleOrDefault();

			Console.WriteLine("UserId: " + taskMember.LiuId);

			if (user == Guid.Empty)
			{
				Console.WriteLine("User not found.");
				return BadRequest();
			}
			if (task.Users == null)
			{
				return BadRequest();
			}

			foreach (TaskMember tm1 in task.Users)
			{
				Console.WriteLine(tm1.UserId);
			}

			if (task.Users.Any(tm => tm.UserId == user))
			{
				return BadRequest();
			}

			task.Users.Add(
				new TaskMember
				{
					TaskId = task.Id,
					UserId = user,
					User = db.User.Where(u => u.Id == user).SingleOrDefault(),
				}
			);

			db.SaveChanges();

			return Ok();
		}

		[HttpDelete("task/member")]
		public ActionResult RemoveTaskMemebers(TaskMemberCreation taskMember)
		{
			if (taskMember.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == taskMember.TaskId)
				.Single();

			Console.WriteLine(task.Users.ToString());

			if (task == null)
			{
				return BadRequest();
			}

			var user = db
				.User.Where(user => user.LiuId == taskMember.LiuId)
				.Select(user => user.Id)
				.SingleOrDefault();

			if (user == Guid.Empty)
			{
				Console.WriteLine("User not found.");
				return BadRequest();
			}
			if (task.Users == null)
			{
				return BadRequest();
			}

			var taskMemberToRemove = task.Users.SingleOrDefault(tm => tm.UserId == user);

			if (taskMemberToRemove == null)
			{
				return BadRequest();
			}

			task.Users.Remove(taskMemberToRemove);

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

			var task = new Task
			{
				Name = taskCreation.Name,
				Activity = taskCreation.Activity,
				StartDate = startDate,
				Users = [],
				Favourites = [],
			};

			foreach (User matchedUser in matchedUsers)
			{
				task.Users.Add(
					new TaskMember
					{
						TaskId = task.Id,
						UserId = matchedUser.Id,
						User = matchedUser,
					}
				);
			}

			db.Task.Add(task);

			db.SaveChanges();

			bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);

			return Ok(task.ToTaskView(isFavourite));
		}

		[HttpGet("tasks")]
		public ActionResult<TaskViewResponse> GetTaskList(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.FavouriteAsc,
			[FromQuery] string search = ""
		)
		{
			List<TaskView> taskViews = [];

			search = $"%{search}%";

			int skip = (page - 1) * pageSize;
			int take = pageSize;

			var tasksQuery = db
				.Task.Include(task => task.Users)
				.Include(task => task.Favourites)
				.Where(task =>
					EF.Functions.Like(task.Name, search) || EF.Functions.Like(task.Activity, search)
				);

			if (tasksQuery == null)
			{
				return BadRequest();
			}

			switch (sortedBy)
			{
				case TaskSortedBy.NameAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Name);
					break;
				case TaskSortedBy.NameDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Name);
					break;
				case TaskSortedBy.ActivityAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Activity);
					break;
				case TaskSortedBy.ActivityDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Activity);
					break;
				case TaskSortedBy.StartDateAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.StartDate);
					break;
				case TaskSortedBy.StartDateDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.StartDate);
					break;
				case TaskSortedBy.StatusAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
					break;
				case TaskSortedBy.StatusDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
					break;
				case TaskSortedBy.FavouriteAsc:
					tasksQuery = tasksQuery.OrderByDescending(task =>
						task.Favourites.Any(fav => fav.UserId == session.UserId)
					);
					break;
				case TaskSortedBy.UsersAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Users.Count());
					break;
				case TaskSortedBy.UsersDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Users.Count());
					break;
				default:
					return BadRequest();
			}

			int totalCount = tasksQuery.Count();

			tasksQuery = tasksQuery.Skip(skip).Take(take);
			var allTasks = tasksQuery.ToList();

<<<<<<< HEAD
			// Console.WriteLine(allTasks[0].TaskMembers);
=======
			Console.WriteLine(allTasks[0].Users);
>>>>>>> 3930a9dc165c9256a85319360291edce9a77ee4c

			allTasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);
				taskViews.Add(task.ToTaskView(isFavourite));
			});

			// Calculate total count of tasks


			// Calculate total pages based on the total count and page size
			int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

			// Create the response object with tasks and total pages
			var response = new TaskViewResponse
			{
				Tasks = taskViews,
				TotalPages = totalPages
			};
			return Ok(response);
		}



		[HttpGet("admin/tasks")]
		public ActionResult<TaskViewResponse> GetAdminTaskList(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.StartDateDesc,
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
				.Where(task =>
					EF.Functions.Like(task.Name, search)
					&& task.Users.Any(user => user.UserId == session.UserId)
				);

			switch (sortedBy)
			{
				case TaskSortedBy.NameAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Name);
					break;
				case TaskSortedBy.NameDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Name);
					break;
				case TaskSortedBy.ActivityAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Activity);
					break;
				case TaskSortedBy.ActivityDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Activity);
					break;
				case TaskSortedBy.StartDateAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.StartDate);
					break;
				case TaskSortedBy.StartDateDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.StartDate);
					break;
				case TaskSortedBy.StatusAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
					break;
				case TaskSortedBy.StatusDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
					break;
				case TaskSortedBy.FavouriteAsc:
					tasksQuery = tasksQuery.OrderByDescending(task =>
						task.Favourites.Any(fav => fav.UserId == session.UserId)
					);
					break;
				case TaskSortedBy.UsersAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.Users.Count());
					break;
				case TaskSortedBy.UsersDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.Users.Count());
					break;
				default:
					return BadRequest();
			}

			int totalCount = tasksQuery.Count();

			tasksQuery = tasksQuery.Skip(skip).Take(take);
			var allTasks = tasksQuery.ToList();

			allTasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);
				taskViews.Add(task.ToTaskView(isFavourite));
			});
			
			int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

			var response = new TaskViewResponse
			{
				Tasks = taskViews,
				TotalPages = totalPages
			};
			return Ok(response);
		}

		[HttpGet("task/{id_string}")]
		public ActionResult<TaskView> GetTask(string id_string)
		{
			Console.WriteLine("GetTask");
			Guid id = Guid.Parse(id_string);
			if (id == Guid.Empty)
			{
				return BadRequest();
			}

			Console.WriteLine("GetTask: " + id.ToString());

			var task = db
				.Task.Include(task => task.Users)
				.Where(task => task.Id == id)
				.FirstOrDefault();

			if (task == null)
			{
				Console.WriteLine("Task not found");
				return NotFound();
			}

			TaskStatus status;
			if (task.EndDate != null)
			{
				status = TaskStatus.Archived;
			}
			else
			{
				status = TaskStatus.Active;
			}

			List<UserView> userViews = [];

			task.Users.ToList()
				.ForEach(user =>
				{
					var userView = new UserView
					{
						Id = user.UserId.ToString(),
						LiuId = user.User.LiuId,
					};
					userViews.Add(userView);
				});

			Console.WriteLine("UserViews: " + userViews.ToString());

			TaskView taskView = new TaskView
			{
				Id = task.Id.ToString(),
				Activity = task.Activity,
				Name = task.Name,
				Users = userViews,
				StartDate = task.StartDate.ToString("yyyy-MM-dd"),
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
				IsFavourite = true,
			};

			Console.WriteLine("TaskView: " + taskView.ToString());

			return Ok(task.ToTaskView(isFavourite: false));
		}

		[HttpPost("task/month")]
		public IActionResult AddTaskMonth([FromBody] TaskMonthRequest taskMonthRequest)
		{
			var userId = session.UserId;
			try
			{
				db.TaskMonthMappings.Add(
					new TaskMonthMapping
					{
						TaskId = Guid.Parse(taskMonthRequest.TaskId),
						Year = taskMonthRequest.Year,
						Month = taskMonthRequest.Month,
						UserId = userId,
					}
				);
				db.SaveChanges();

				Console.WriteLine("TaskMonthMapping added");
				return Ok();
			}
			catch (DbUpdateException)
			{
				Console.WriteLine("TaskMonthMapping already exists");
				return Ok();
			}
		}

		[HttpDelete("task/month")]
		public IActionResult DeleteTaskMonth([FromBody] TaskMonthMapping taskMonthMapping)
		{
			var userId = session.UserId;

			var taskMonthMappingToDelete = db
				.TaskMonthMappings.Where(t =>
					t.TaskId == taskMonthMapping.TaskId
					&& t.Year == taskMonthMapping.Year
					&& t.Month == taskMonthMapping.Month
					&& t.UserId == userId
				)
				.FirstOrDefault();

			if (taskMonthMappingToDelete != null)
			{
				db.TaskMonthMappings.Remove(taskMonthMappingToDelete);
				db.SaveChanges();
			}

			return Ok();
		}

		[HttpPost("task/copyMonths")]
		public IActionResult CopyTaskMonths([FromBody] CopyMonthRequest CopyMonthRequest)
		{
			var userId = session.UserId;

			// find the latest task month and year a user has
			var latestTaskMonthMapping = db
				.TaskMonthMappings.Where(t => t.UserId == userId)
				.OrderByDescending(t => t.Year)
				.ThenByDescending(t => t.Month)
				.FirstOrDefault();
			if (latestTaskMonthMapping == null)
			{
				return NotFound("No task month mapping found");
			}

			// 	find all task month mappings for the latest month and year
			var taskMonthMappingsToCopy = db
				.TaskMonthMappings.Where(t =>
					t.UserId == userId
					&& t.Year == latestTaskMonthMapping.Year
					&& t.Month == latestTaskMonthMapping.Month
				)
				.ToList();
			if (taskMonthMappingsToCopy == null)
			{
				return NotFound("No task month mapping found");
			}

			// copy the task month mappings to the new month and year
			foreach (var taskMonthMapping in taskMonthMappingsToCopy)
			{
				db.TaskMonthMappings.Add(
					new TaskMonthMapping
					{
						TaskId = taskMonthMapping.TaskId,
						Year = CopyMonthRequest.Year,
						Month = CopyMonthRequest.Month,
						UserId = userId,
					}
				);
			}
			db.SaveChanges();
			return Ok();
		}
	}
}
