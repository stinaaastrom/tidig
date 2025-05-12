using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Microsoft.OpenApi.Any;
	using Models;
	using YamlDotNet.Serialization;

	[ApiController]
	public class ReportController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		public static List<ReportRow<T>> FilterEmptyReportRows<T>(List<ReportRow<T>> report)
		{
			return [.. report.Where(row => row.Values.Any(v => v.Minutes != 0))];
		}

		public static List<EntityReport<T, U>> FilterEmptyEntityReport<T, U>(
			List<EntityReport<T, U>> report
		)
		{
			return
			[
				.. report
					.Where(row => row.Rows.Any(r => r.Values.Any(v => v.Minutes != 0)))
					.Select(row => new EntityReport<T, U>
					{
						Entity = row.Entity,
						Rows = FilterEmptyReportRows(row.Rows),
					}),
			];
		}

		//-----------------Users/month view-----------------//
		[HttpGet("report/users")]
		public async Task<ActionResult<List<ReportRow<UserView>>>> GetUsersReport(
			[FromQuery] int? year,
			[FromQuery] bool? excludeEmpty = false
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;

			// Get all users with their time entries for the specified year in a single query
			var users = await db
				.User.Include(u => u.Times.Where(t => t.Date.Year == year))
				.ToListAsync();

			// Process the data in memory to create the report rows
			var reportRows = users
				.Select(user => new ReportRow<UserView>
				{
					Item = user.ToUserView(),
					Name = user.LiuId, // Using LiuId as the display name
					Values = Enum.GetValues<Month>()
						.Select(month => new MonthValue
						{
							Month = month,
							Minutes = user
								.Times.Where(t =>
									t.Date.Month == (int)month + 1 && t.Date.Year == year
								)
								.Sum(t => t.Minutes),
						})
						.ToList(),
				})
				.ToList();

			// Filter out empty report rows if requested
			if (excludeEmpty == true)
			{
				reportRows = FilterEmptyReportRows(reportRows);
			}

			return Ok(reportRows);
		}

		//-----------------Total for task/month view-----------------//
		//TODO: Skapa sortering, ex att sortera efter namn, sortera efter mest-till-minst tid
		// och sortera så att tasks med tid/ingen tid kommer först
		[HttpGet("report/task")]
		public async Task<ActionResult<List<ReportRow<TaskView>>>> GetTasksReport(
			[FromQuery] int? year,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.StartDateDesc,
			[FromQuery] string search = "",
			[FromQuery] bool? excludeEmpty = false
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;

			search = $"%{search}%";

			// Get all tasks with their time entries for the specified year in a single query
			IQueryable<Task> tasksQuery = db
				.Task.Where(task =>
					(task.StartDate.Year <= year)
					&& (
						EF.Functions.Like(task.Name, search)
						|| EF.Functions.Like(task.Activity, search)
					)
				)
				.Include(task => task.Times.Where(t => t.Date.Year == year));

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
					tasksQuery = tasksQuery.OrderBy(task => task.TaskMembers.Count());
					break;
				case TaskSortedBy.UsersDesc:
					tasksQuery = tasksQuery.OrderByDescending(task => task.TaskMembers.Count());
					break;
				default:
					return BadRequest();
			}
			var tasks = await tasksQuery.ToListAsync();

			// Process the data in memory to create the report rows
			var reportRows = tasks
				.Select(task => new ReportRow<TaskView>
				{
					Item = task.ToTaskView(),
					Name = task.Name, // Using Task name as the display name
					Values = Enum.GetValues<Month>()
						.Select(month => new MonthValue
						{
							Month = month,
							Minutes = task
								.Times.Where(t =>
									t.Date.Month == (int)month + 1 && t.Date.Year == year
								)
								.Sum(t => t.Minutes),
						})
						.ToList(),
				})
				.ToList();

			// Filter out empty report rows if requested
			if (excludeEmpty == true)
			{
				reportRows = FilterEmptyReportRows(reportRows);
			}

			return Ok(reportRows);
		}

		//-----------------Users/task [multiple] view-----------------//
		[HttpPost("report/users-task")]
		// public async Task<ActionResult<List<UserTaskReport>>> GetUsersTaskReport(
		public async Task<ActionResult<List<EntityReport<UserView, TaskView>>>> GetUsersTaskReport(
			[FromQuery] int? year,
			[FromBody] List<Guid> userIds,
			[FromQuery] bool? excludeEmpty = false
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;

			// Query 1: Get all users with the provided IDs
			var users = await db
				.User.Where(user => userIds.Count == 0 || userIds.Contains(user.Id))
				.ToListAsync();

			if (users.Count == 0)
			{
				return NotFound("No users found with the provided IDs");
			}

			var userIdsFromUsers = users.Select(u => u.Id).ToList();

			// Query 2: Get all task memberships for these users
			var taskMemberships = await db
				.Task.Where(t => t.TaskMembers.Any(tm => userIdsFromUsers.Contains(tm.UserId)))
				.SelectMany(t => t.TaskMembers.Where(tm => userIdsFromUsers.Contains(tm.UserId)))
				.Select(tm => new { tm.TaskId, tm.UserId })
				.ToListAsync();

			// Get all task IDs that any of these users are members of
			var allTaskIds = taskMemberships.Select(tm => tm.TaskId).Distinct().ToList();

			// Query 3: Get all tasks in a single query
			var tasks = await db.Task.Where(t => allTaskIds.Contains(t.Id)).ToListAsync();

			// Query 4: Get all time entries for these users and tasks in this year
			var allTimeEntries = await db
				.Time.Where(time =>
					userIdsFromUsers.Contains(time.UserId)
					&& allTaskIds.Contains(time.TaskId)
					&& time.Date.Year == year
				)
				.ToListAsync();

			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			// var userReports = new List<UserTaskReport>();
			var userReports = new List<EntityReport<UserView, TaskView>>();

			foreach (var user in users)
			{
				// Get tasks this user is a member of
				var userTaskIds = taskMemberships
					.Where(tm => tm.UserId == user.Id)
					.Select(tm => tm.TaskId)
					.ToList();

				var userTasks = tasks.Where(t => userTaskIds.Contains(t.Id)).ToList();

				// Get time entries for this user
				var userTimeEntries = allTimeEntries.Where(time => time.UserId == user.Id).ToList();

				var taskReports = new List<ReportRow<TaskView>>();

				foreach (var task in userTasks)
				{
					// Filter time entries for this specific task
					var taskTimeEntries = userTimeEntries
						.Where(time => time.TaskId == task.Id)
						.ToList();

					var monthValues = allMonths
						.Select(month =>
						{
							int monthNumber = (int)month + 1;
							int totalMins = taskTimeEntries
								.Where(time => time.Date.Month == monthNumber)
								.Sum(time => time.Minutes);

							return new MonthValue { Month = month, Minutes = totalMins };
						})
						.ToList();

					taskReports.Add(
						new ReportRow<TaskView>
						{
							Item = task.ToTaskView(),
							Name = task.Name,
							Values = monthValues,
						}
					);
				}

				userReports.Add(
					new EntityReport<UserView, TaskView>
					{
						Entity = user.ToUserView(),
						Rows = taskReports,
					}
				);
			}

			if (excludeEmpty == true)
			{
				userReports = FilterEmptyEntityReport(userReports);
			}

			return Ok(userReports);
		}

		//-----------------Task/User [multiple] view-----------------//
		[HttpPost("report/tasks-user")]
		public async Task<ActionResult<List<EntityReport<TaskView, UserView>>>> GetTasksUserReport(
			[FromQuery] int? year,
			[FromBody] List<Guid> taskIds,
			[FromQuery] bool? excludeEmpty = false
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;

			// Query 1: Get all tasks with the provided IDs
			var tasks = await db
				.Task.Where(task => taskIds.Count == 0 || taskIds.Contains(task.Id))
				.ToListAsync();

			if (tasks.Count == 0)
			{
				return NotFound("No tasks found with the provided IDs");
			}

			var taskIdsFromTasks = tasks.Select(t => t.Id).ToList();

			// Query 2: Get all task members for these tasks
			var taskMemberships = await db
				.Task.Where(t => taskIdsFromTasks.Contains(t.Id))
				.SelectMany(t => t.TaskMembers)
				.Select(tm => new { tm.TaskId, tm.UserId })
				.ToListAsync();

			// Get all user IDs that are members of any of these tasks
			var allUserIds = taskMemberships.Select(tm => tm.UserId).Distinct().ToList();

			// Query 3: Get all users in a single query
			var users = await db.User.Where(user => allUserIds.Contains(user.Id)).ToListAsync();

			// Query 4: Get all time entries for these tasks in this year
			var allTimeEntries = await db
				.Time.Where(time =>
					taskIdsFromTasks.Contains(time.TaskId) && time.Date.Year == year
				)
				.ToListAsync();

			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			var taskReports = new List<EntityReport<TaskView, UserView>>();

			foreach (var task in tasks)
			{
				// Get users for this task
				var taskUserIds = taskMemberships
					.Where(tm => tm.TaskId == task.Id)
					.Select(tm => tm.UserId)
					.ToList();

				var taskUsers = users.Where(u => taskUserIds.Contains(u.Id)).ToList();

				// Get time entries for this task
				var taskTimeEntries = allTimeEntries.Where(time => time.TaskId == task.Id).ToList();

				var userReports = new List<ReportRow<UserView>>();

				foreach (var user in taskUsers)
				{
					// Filter time entries for this specific user
					var userTimeEntries = taskTimeEntries
						.Where(time => time.UserId == user.Id)
						.ToList();

					var monthValues = allMonths
						.Select(month =>
						{
							int monthNumber = (int)month + 1;
							int totalMins = userTimeEntries
								.Where(time => time.Date.Month == monthNumber)
								.Sum(time => time.Minutes);

							return new MonthValue { Month = month, Minutes = totalMins };
						})
						.ToList();

					userReports.Add(
						new ReportRow<UserView>
						{
							Item = user.ToUserView(),
							Name = user.LiuId, // Using LiuId as the name as in your original code
							Values = monthValues,
						}
					);
				}

				taskReports.Add(
					new EntityReport<TaskView, UserView>
					{
						Entity = task.ToTaskView(),
						Rows = userReports,
					}
				);
			}

			if (excludeEmpty == true)
			{
				taskReports = FilterEmptyEntityReport(taskReports);
			}

			return Ok(taskReports);
		}

		//-----------------Task/User view OLD VERSION-----------------//
		[HttpGet("report/task/{taskId}")]
		public async Task<ActionResult<List<ReportRow<UserView>>>> GetUserReport(
			[FromRoute] Guid taskId,
			[FromQuery] int? year
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;
			// Get all tasks with their time entries for the specified year in a single query
			var users = await db
				.User.Include(t => t.Times.Where(t => t.Date.Year == year && t.TaskId == taskId))
				.ToListAsync();
			// Process the data in memory to create the report rows
			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			var reportRows = users
				.Select(user => new ReportRow<UserView>
				{
					Item = user.ToUserView(),
					Name = user.LiuId, // Using LiuId as the display name
					Values = Enum.GetValues<Month>()
						.Select(month => new MonthValue
						{
							Month = month,
							Minutes = user
								.Times.Where(t =>
									t.Date.Month == (int)month + 1 && t.Date.Year == year
								)
								.Sum(t => t.Minutes),
						})
						.ToList(),
				})
				.ToList();
			return Ok(reportRows);
		}

		//-----------------User/task view OLD VERSION -----------------//
		// make routes that get the report for a specific user and task, it can be a path param
		[HttpGet("report/user/{userId}")]
		public async Task<ActionResult<List<ReportRow<TaskView>>>> GetTaskReport(
			[FromRoute] Guid userId,
			[FromQuery] int? year
		)
		{
			// Default to the current year
			year ??= DateTime.Now.Year;
			// Get all tasks with their time entries for the specified year in a single query
			var tasks = await db
				.Task.Include(t => t.Times.Where(t => t.Date.Year == year && t.UserId == userId))
				.ToListAsync();
			// Process the data in memory to create the report rows
			var reportRows = tasks
				.Select(task => new ReportRow<TaskView>
				{
					Item = task.ToTaskView(),
					Name = task.Name, // Using Task name as the display name
					Values = Enum.GetValues<Month>()
						.Select(month => new MonthValue
						{
							Month = month,
							Minutes = task
								.Times.Where(t =>
									t.Date.Month == (int)month + 1 && t.Date.Year == year
								)
								.Sum(t => t.Minutes),
						})
						.ToList(),
				})
				.ToList();
			return Ok(reportRows);
		}
	}
}
