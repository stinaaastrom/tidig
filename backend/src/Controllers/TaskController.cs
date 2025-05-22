using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TaskController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		/// <summary>
		/// Update a task.
		/// </summary>
		/// <param name="taskEdit"></param>
		/// <returns></returns>
		[HttpPut("task")]
		public async Task<ActionResult<TaskView>> UpdateTask(TaskEdit taskEdit)
		{
			if (taskEdit.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db.Tasks.Where(task => task.Id == taskEdit.TaskId).SingleAsync();

			if (taskEdit.Activity != null)
				task.Activity = taskEdit.Activity;
			if (taskEdit.Name != null)
				task.Name = taskEdit.Name;
			if (taskEdit.StartDate != null)
				task.StartDate = DateTime.Parse(taskEdit.StartDate);
			if (taskEdit.EndDate != null)
				task.EndDate = DateTime.Parse(taskEdit.EndDate);
			else
				task.EndDate = null;
			await db.SaveChangesAsync();

			return Ok(task.ToTaskView());
		}

		/// <summary>
		/// Connect a task to a user.
		/// </summary>
		/// <param name="taskMember"></param>
		/// <returns></returns>
		[HttpPost("task/member")]
		public async Task<ActionResult> AddTaskMemebers(TaskMemberCreation taskMember)
		{
			if (taskMember.TaskId <= Guid.Empty || string.IsNullOrEmpty(taskMember.LiuId))
			{
				Console.WriteLine("Invalid task member data.");
				Console.WriteLine(taskMember.TaskId);
				return BadRequest("Invalid task member data.");
			}

			Console.WriteLine("AddTaskMemebers: " + taskMember.TaskId.ToString());

			Task? task = null;
			try
			{
<<<<<<< HEAD
				task = db
					.Tasks.Include(task => task.TaskMembers)
					.ThenInclude(tm => tm.User)
					.Where(task => task.Id == taskMember.TaskId)
					.Single();
=======
				task = await db
					.Tasks.Include(task => task.TaskMembers)
					.ThenInclude(tm => tm.User)
					.Where(task => task.Id == taskMember.TaskId)
					.SingleAsync();
>>>>>>> origin/main
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error fetching task: " + ex.Message);
				return BadRequest("Task not found.");
			}

			var user = await db
				.Users.Where(user => user.LiuId == taskMember.LiuId)
				.Select(user => user.Id)
				.SingleOrDefaultAsync();

			if (user == Guid.Empty)
			{
				return BadRequest("User not found.");
			}

			if (task.TaskMembers.Any(tm => tm.UserId == user))
			{
				return BadRequest("User is already a member.");
			}

			task.TaskMembers.Add(new TaskMember { TaskId = task.Id, UserId = user });

			await db.SaveChangesAsync();

			return Ok();
		}

		/// <summary>
		/// Disconnect a task from a user.
		/// </summary>
		/// <param name="taskMember"></param>
		/// <returns></returns>

		[HttpDelete("task/member")]
		public async Task<ActionResult> RemoveTaskMemebers(TaskMemberCreation taskMember)
		{
			if (taskMember.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db
				.Tasks.Include(task => task.TaskMembers)
				.Where(task => task.Id == taskMember.TaskId)
				.SingleAsync();

			Console.WriteLine(task.TaskMembers.ToString());

			if (task == null)
			{
				return BadRequest();
			}

			var user = await db
				.Users.Where(user => user.LiuId == taskMember.LiuId)
				.Select(user => user.Id)
				.SingleOrDefaultAsync();

			if (user == Guid.Empty)
			{
				Console.WriteLine("User not found.");
				return BadRequest();
			}
			if (task.TaskMembers == null)
			{
				return BadRequest();
			}

			var taskMemberToRemove = task.TaskMembers.SingleOrDefault(tm => tm.UserId == user);

			if (taskMemberToRemove == null)
			{
				return BadRequest();
			}

			task.TaskMembers.Remove(taskMemberToRemove);

			await db.SaveChangesAsync();

			return Ok();
		}

		/// <summary>
		/// Create a task.
		/// </summary>
		/// <param name="taskCreation"></param>
		/// <returns></returns>

		[HttpPost("task")]
		public async Task<ActionResult<TaskView>> CreateTask(TaskCreation taskCreation)
		{
			var liuIds = taskCreation.LiuIds ?? [];

			var matchedUsers = await db
				.Users.Where(user => liuIds.Contains(user.LiuId))
				.ToListAsync();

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
				TaskMembers = [],
				Favourites = [],
			};

			foreach (User matchedUser in matchedUsers)
			{
				task.TaskMembers.Add(
					new TaskMember
					{
						TaskId = task.Id,
						UserId = matchedUser.Id,
						User = matchedUser,
					}
				);
			}

			await db.Tasks.AddAsync(task);

			await db.SaveChangesAsync();

			bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);
			bool isMember = task.TaskMembers.Any(fav => fav.UserId == session.UserId);

			return Ok(task.ToTaskView(isFavourite, isMember));
		}

		/// <summary>
		/// Get a list of tasks connected to a user
		/// </summary>
		/// <param name="page"></param>
		/// <param name="pageSize"></param>
		/// <param name="filteredBy"></param>
		/// <param name="sortedBy"></param>
		/// <param name="search"></param>
		/// <param name="userId"></param>
		/// <returns></returns>

		[HttpGet("tasks")]
		public async Task<ActionResult<Paginated<TaskView>>> GetTaskList(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] TaskFilteredBy filteredBy = TaskFilteredBy.All,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.FavouriteAsc,
			[FromQuery] string search = "",
			[FromQuery] Guid? userId = null
		)
		{
			List<TaskView> taskViews = [];

			search = $"%{search}%";

			int skip = (page - 1) * pageSize;
			int take = pageSize;

			if (userId == null || userId == Guid.Empty)
			{
				userId = session.UserId;
			}
			else
			{
<<<<<<< HEAD
				userId = db
=======
				userId = await db
>>>>>>> origin/main
					.Users.Where(user => user.Id == userId)
					.Select(user => user.Id)
					.SingleOrDefaultAsync();
			}
			var tasksQuery = db
				.Tasks.Include(task => task.TaskMembers)
				.ThenInclude(taskMember => taskMember.User)
				.Include(task => task.Favourites)
				.Where(task =>
					(
						EF.Functions.Like(task.Name, search)
						|| EF.Functions.Like(task.Activity, search)
					) && task.TaskMembers.Any(user => user.UserId == userId)
				);

			// FIXME: "tasksQuery is not null here"
			// if (tasksQuery == null)
			// {
			// 	return BadRequest();
			// }

			// FIXME: Filters away archivations in the future, is this intended?
			switch (filteredBy)
			{
				case TaskFilteredBy.Active:
					tasksQuery = tasksQuery.Where(task => task.EndDate == null);
					break;
				case TaskFilteredBy.Archived:
					tasksQuery = tasksQuery.Where(task => task.EndDate != null);
					break;
				default:
					break;
			}

			// Console.WriteLine("sortedBy: " + sortedBy.ToString());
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
				// FIXME: Try to remove EndDateAsc/Desc since StatusAsc/Desc exists
				case TaskSortedBy.EndDateAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
					break;
				case TaskSortedBy.EndDateDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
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
				case TaskSortedBy.FavouriteDesc:
					tasksQuery = tasksQuery.OrderBy(task =>
						task.Favourites.Any(fav => fav.UserId == session.UserId)
					);
					break;
				case TaskSortedBy.UsersAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.TaskMembers.Count());
					break;
				case TaskSortedBy.UsersDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.TaskMembers.Count());
					break;
				default:
					return BadRequest();
			}

			int totalCount = await tasksQuery.CountAsync();

			tasksQuery = tasksQuery.Skip(skip).Take(take);
			var allTasks = await tasksQuery.ToListAsync();

			allTasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);
				bool isMember = task.TaskMembers.Any(tm => tm.UserId == session.UserId);
				taskViews.Add(task.ToTaskView(isFavourite, isMember));
			});

			// Calculate total count of tasks


			// Calculate total pages based on the total count and page size
			int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

			// Create the response object with tasks and total pages
			var response = new Paginated<TaskView> { Items = taskViews, TotalPages = totalPages };
			return Ok(response);
		}

		/// <summary>
		/// Get a list of all tasks
		/// </summary>
		/// <param name="page"></param>
		/// <param name="pageSize"></param>
		/// <param name="filteredBy"></param>
		/// <param name="sortedBy"></param>
		/// <param name="search"></param>
		/// <returns></returns>

		[HttpGet("admin/tasks")]
		public async Task<ActionResult<Paginated<TaskView>>> GetAdminTaskList(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] TaskFilteredBy filteredBy = TaskFilteredBy.All,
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
				.Tasks.Include(task => task.TaskMembers)
				.ThenInclude(taskMember => taskMember.User)
				.Include(task => task.Favourites.Where(f => f.UserId == session.UserId))
				.Where(task =>
					(
						EF.Functions.Like(task.Name, search)
						|| EF.Functions.Like(task.Activity, search)
					)
				);

			//FIXME: "tasksQuery is not null here"
			//if (tasksQuery == null)
			//{
			//		return BadRequest();
			//		}

			switch (filteredBy)
			{
				case TaskFilteredBy.Active:
					tasksQuery = tasksQuery.Where(task => task.EndDate == null);
					break;
				case TaskFilteredBy.Archived:
					tasksQuery = tasksQuery.Where(task => task.EndDate != null);
					break;
				default:
					break;
			}

			Console.WriteLine("sortedBy: " + sortedBy.ToString());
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
				case TaskSortedBy.EndDateAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
					break;
				case TaskSortedBy.EndDateDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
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
				case TaskSortedBy.FavouriteDesc:
					tasksQuery = tasksQuery.OrderBy(task =>
						task.Favourites.Any(fav => fav.UserId == session.UserId)
					);
					break;
				case TaskSortedBy.UsersAsc:
					tasksQuery = tasksQuery.OrderBy(task => task.TaskMembers.Count());
					break;
				case TaskSortedBy.UsersDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.TaskMembers.Count());
					break;
				default:
					return BadRequest();
			}

			int totalCount = await tasksQuery.CountAsync();

			tasksQuery = tasksQuery.Skip(skip).Take(take);
			var allTasks = await tasksQuery.ToListAsync();

			allTasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);
				bool isMember = task.TaskMembers.Any(tm => tm.UserId == session.UserId);
				taskViews.Add(task.ToTaskView(isFavourite, isMember));
			});

			int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

			var response = new Paginated<TaskView> { Items = taskViews, TotalPages = totalPages };
			return Ok(response);
		}

		/// <summary>
		/// Get a task by ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>

		[HttpGet("task/{id}")]
		public async Task<ActionResult<TaskView>> GetTask(Guid id)
		{
			Console.WriteLine("GetTask");

			if (Guid.Empty == id)
			{
				return BadRequest();
			}

			Console.WriteLine("GetTask: " + id.ToString());

			var task = await db
				.Tasks.Include(task => task.TaskMembers)
				.ThenInclude(taskMember => taskMember.User)
				.ThenInclude(task => task.Favourites)
				.Where(task => task.Id == id)
				.FirstOrDefaultAsync();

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

			task.TaskMembers.ToList()
				.ForEach(member =>
				{
					userViews.Add(member.User.ToUserView());
				});

			Console.WriteLine("UserViews: " + userViews.ToString());

			bool isFavourite = task.Favourites.Any(fav => fav.UserId == session.UserId);

			bool isMemeber = task.TaskMembers.Any(tm => tm.UserId == session.UserId);

			TaskView taskView = new TaskView
			{
				Id = task.Id.ToString(),
				Activity = task.Activity,
				Name = task.Name,
				Users = userViews,
				StartDate = task.StartDate.ToString("yyyy-MM-dd"),
				EndDate = task.EndDate?.ToString("yyyy-MM-dd") ?? "",
				Status = status, // TODO: This results in a 0 or 1 being sent. Maybe ugly. Status == 0: active, status == 1: archived.
				IsFavourite = isFavourite,
				IsMember = isMemeber,
			};

			Console.WriteLine("TaskView: " + taskView.ToString());

			return Ok(task.ToTaskView(isFavourite, isMemeber));
		}

		/// <summary>
		/// Add a task month mapping for a user.
		/// </summary>
		/// <param name="taskMonthRequest"></param>
		/// <returns></returns>

		[HttpPost("task/month")]
		public async Task<IActionResult> AddTaskMonth([FromBody] TaskMonthRequest taskMonthRequest)
		{
			var userId = session.UserId;
			try
			{
				await db.TaskMonthMappings.AddAsync(
					new TaskMonthMapping
					{
						TaskId = Guid.Parse(taskMonthRequest.TaskId),
						Year = taskMonthRequest.Year,
						Month = taskMonthRequest.Month,
						UserId = userId,
					}
				);
				await db.SaveChangesAsync();

				Console.WriteLine("TaskMonthMapping added");
				return Ok();
			}
			catch (DbUpdateException)
			{
				Console.WriteLine("TaskMonthMapping already exists");
				return Ok();
			}
		}

		/// <summary>
		/// Delete a task month mapping for a user.
		/// </summary>
		/// <param name="taskMonthRequest"></param>
		/// <returns></returns>

		[HttpDelete("task/month")]
		public async Task<IActionResult> DeleteTaskMonth(
			[FromBody] TaskMonthRequest taskMonthRequest
		)
		{
			var userId = session.UserId;

			var taskMonthMappingToDelete = await db
				.TaskMonthMappings.Where(t =>
					t.TaskId == Guid.Parse(taskMonthRequest.TaskId)
					&& t.Year == taskMonthRequest.Year
					&& t.Month == taskMonthRequest.Month
					&& t.UserId == userId
				)
				.FirstOrDefaultAsync();

			if (taskMonthMappingToDelete != null)
			{
				db.TaskMonthMappings.Remove(taskMonthMappingToDelete);
				await db.SaveChangesAsync();
			}

			return Ok();
		}

		/// <summary>
		/// Get all members of a task.
		/// </summary>
		/// <param name="taskIds"></param>
		/// <returns></returns>

		//curl -G http://localhost:5142/members-of-tasks/"6583CC00-7E7A-4432-B5AE-A87B8F549665,4E75AF36-D332-41B6-AE2E-4EABF18F8E73"
		[HttpGet("members-of-tasks/{taskIds}")]
		public async Task<IActionResult> GetMembersOfTasks(string taskIds)
		{
			List<Guid> taskIdList;
			try
			{
				taskIdList = taskIds.Split(',').Select(Guid.Parse).ToList();
			}
			catch (FormatException)
			{
				Console.WriteLine("Error parsing task IDs: ");
				return BadRequest();
			}

			if (taskIdList == null || taskIdList.Count == 0)
			{
				return BadRequest();
			}

			// Extract members from the tasks.
			var members = await db
				.Tasks.Include(task => task.TaskMembers)
				.Where(task => taskIdList.Contains(task.Id))
				.SelectMany(task => task.TaskMembers)
				.Select(tm => new UserView
				{
					Id = tm.UserId,
					LiuId = tm.User.LiuId,
					Name = tm.User.Name,
					EmploymentPercentage = tm.User.EmploymentPercentage,
					Email = tm.User.Email,
					StartDate = tm.User.StartDate,
				})
				.ToListAsync();

			if (members == null || members.Count == 0)
			{
				return BadRequest();
			}

			// Remove potential duplicates.
			members = members.GroupBy(m => m.Id).Select(g => g.First()).ToList();

			return Ok(members);
		}

		/// <summary>
		/// Copy task months from the latest month and year to a new month and year.
		/// </summary>
		/// <param name="CopyMonthRequest"></param>
		/// <returns></returns>

		[HttpPost("task/copyMonths")]
		public async Task<IActionResult> CopyTaskMonths(
			[FromBody] CopyMonthRequest CopyMonthRequest
		)
		{
			var userId = session.UserId;

			// find the latest task month and year a user has
			var latestTaskMonthMapping = await db
				.TaskMonthMappings.Where(t => t.UserId == userId)
				.OrderByDescending(t => t.Year)
				.ThenByDescending(t => t.Month)
				.FirstOrDefaultAsync();
			if (latestTaskMonthMapping == null)
			{
				return NotFound("No task month mapping found");
			}

			// 	find all task month mappings for the latest month and year
			var taskMonthMappingsToCopy = await db
				.TaskMonthMappings.Where(t =>
					t.UserId == userId
					&& t.Year == latestTaskMonthMapping.Year
					&& t.Month == latestTaskMonthMapping.Month
				)
				.ToListAsync();
			if (taskMonthMappingsToCopy == null)
			{
				return NotFound("No task month mapping found");
			}

			// copy the task month mappings to the new month and year
			foreach (var taskMonthMapping in taskMonthMappingsToCopy)
			{
				await db.TaskMonthMappings.AddAsync(
					new TaskMonthMapping
					{
						TaskId = taskMonthMapping.TaskId,
						Year = CopyMonthRequest.Year,
						Month = CopyMonthRequest.Month,
						UserId = userId,
					}
				);
			}
			await db.SaveChangesAsync();
			return Ok();
		}

		/// <summary>
		/// Search for users that are not already members of a task.
		/// </summary>
		/// <param name="taskId"></param>
		/// <param name="count"></param>
		/// <param name="search"></param>
		/// <returns></returns>

		[HttpGet("task/userSearch")]
		public async Task<ActionResult<List<UserView>>> TaskUserSearch(
			[FromQuery] Guid taskId,
			[FromQuery] int count = 10,
			[FromQuery] string search = ""
		)
		{
			// find all users that are not already members of the task
			var users = await db
				.Users.Include(user => user.TaskMembers)
				.Where(user =>
					(
						EF.Functions.Like(user.Name, $"%{search}%")
						|| EF.Functions.Like(user.LiuId, $"%{search}%")
						|| EF.Functions.Like(user.Email, $"%{search}%")
					) && !user.TaskMembers.Any(tm => tm.TaskId == taskId)
				)
				.Take(count)
				.ToListAsync();

			List<UserView> userViews = users.Select(user => user.ToUserView()).ToList();

			return Ok(userViews);
		}
	}
}
