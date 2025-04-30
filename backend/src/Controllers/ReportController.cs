using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using Microsoft.EntityFrameworkCore;
	using Microsoft.OpenApi.Any;
	using Models;
	using YamlDotNet.Serialization;

	[ApiController]
	public class ReportController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		//-----------------Users/month view-----------------//
		[HttpGet("report/users")]
		public async Task<ActionResult<List<ReportRow<UserView>>>> GetUsersReport(
			[FromQuery] int year = -1
		)
		{
			// Default to the current year if year is -1
			year = year == -1 ? DateTime.Now.Year : year;

			// Get all users with their time entries for the specified year in a single query
			var users = await db
				.User // Note: changed 'User' to 'Users' assuming that's your DbSet name
				.Include(u => u.Times.Where(t => t.Date.Year == year))
				.ToListAsync();

			// Process the data in memory to create the report rows
			var reportRows = users
				.Select(user => new ReportRow<UserView>
				{
					Item = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId },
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

		//-----------------Total for task/month view-----------------//
		//TODO: Skapa sortering, ex att sortera efter namn, sortera efter mest-till-minst tid
		// och sortera så att tasks med tid/ingen tid kommer först
		[HttpGet("report/task")]
		public async Task<ActionResult<List<ReportRow<TaskView>>>> GetTasksReport(
			[FromQuery] int year = -1,
			[FromQuery] TaskSortedBy sortedBy = TaskSortedBy.StartDateDesc
		)
		{
			// Default to the current year if year is -1
			year = year == -1 ? DateTime.Now.Year : year;

			// Get all tasks with their time entries for the specified year in a single query
			IQueryable<Task> tasksQuery = db
				.Task.Where(task => task.StartDate.Year <= year)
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
						task.Favourites.Any(fav => fav.UserId == session.UserId));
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

			return Ok(reportRows);
		}

		//-----------------Users/task [multiple] view-----------------//
		[HttpGet("report/users-task")]
		public async Task<ActionResult<List<UserTaskReport>>> GetUsersTaskReport(
			[FromQuery] List<Guid> userIds,
			[FromQuery] int year = -1
		)
		{
			if (userIds == null || userIds.Count == 0)
			{
				return BadRequest("Please supply at least one userId via ?userIds=…");
			}

			year = year == -1 ? DateTime.Now.Year : year;
			var users = await db.User.Where(user => userIds.Contains(user.Id)).ToListAsync();
			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			var userReports = new List<UserTaskReport>();

			foreach (var user in users)
			{
				var tasks = await db
					.Task.Where(t => t.TaskMembers.Any(tm => tm.UserId == user.Id))
					.Include(t =>
						t.Times.Where(time => time.UserId == user.Id && time.Date.Year == year)
					)
					.ToListAsync();

				var taskReports = tasks
					.Select(task => new ReportRow<TaskView>
					{
						Item = task.ToTaskView(),
						Name = task.Name,
						Values = allMonths
							.Select(month =>
							{
								int monthNumber = (int)month + 1;
								int totalMins = task
									.Times.Where(time =>
										time.Date.Year == year && time.Date.Month == monthNumber
									)
									.Sum(time => time.Minutes);

								return new MonthValue { Month = month, Minutes = totalMins };
							})
							.ToList(),
					})
					.ToList();

				userReports.Add(
					new UserTaskReport
					{
						User = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId },
						TaskReports = taskReports,
					}
				);
			}
			return Ok(userReports);
		}

		//-----------------Task/User [multiple] view-----------------//
		[HttpGet("report/tasks-user")]
		public async Task<ActionResult<List<TaskUserReport>>> GetTasksUserReport(
			[FromQuery] List<Guid> taskIds,
			[FromQuery] int year = -1
		)
		{
			if (taskIds == null || taskIds.Count == 0)
			{
				return BadRequest("Please supply at least one taskId via ?taskIds=…");
			}

			year = year == -1 ? DateTime.Now.Year : year;

			var tasks = await db
				.Task.Where(t => t.StartDate.Year <= year && taskIds.Contains(t.Id))
				.ToListAsync();

			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			var taskReports = new List<TaskUserReport>();

			foreach (var task in tasks)
			{
				var users = await db
					.User.Where(u => u.TaskMembers.Any(tm => tm.TaskId == task.Id))
					.Include(u =>
						u.Times.Where(time => time.TaskId == task.Id && time.Date.Year == year)
					)
					.ToListAsync();

				var userReports = users
					.Select(user => new ReportRow<UserView>
					{
						Item = user.ToUserView(),
						Name = user.LiuId,
						Values = allMonths
							.Select(month =>
							{
								int monthNumber = (int)month + 1;
								int totalMinutes = user
									.Times.Where(time =>
										time.Date.Year == year && time.Date.Month == monthNumber
									)
									.Sum(time => time.Minutes);
								return new MonthValue { Month = month, Minutes = totalMinutes };
							})
							.ToList(),
					})
					.ToList();
				taskReports.Add(
					new TaskUserReport { Task = task.ToTaskView(), UserReports = userReports }
				);
			}
			return Ok(taskReports);
		}

		//-----------------Task/User view OLD VERSION-----------------//
		[HttpGet("report/task/{taskId}")]
		public async Task<ActionResult<List<ReportRow<UserView>>>> GetUserReport(
			[FromRoute] Guid taskId,
			[FromQuery] int year = -1
		)
		{
			// Default to the current year if year is -1
			year = year == -1 ? DateTime.Now.Year : year;
			// Get all tasks with their time entries for the specified year in a single query
			var users = await db
				.User.Include(t => t.Times.Where(t => t.Date.Year == year && t.TaskId == taskId))
				.ToListAsync();
			// Process the data in memory to create the report rows
			var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
			var reportRows = users
				.Select(user => new ReportRow<UserView>
				{
					Item = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId },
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
			[FromQuery] int year = -1
		)
		{
			// Default to the current year if year is -1
			year = year == -1 ? DateTime.Now.Year : year;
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
