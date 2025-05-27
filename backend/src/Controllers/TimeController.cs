using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.Threading.Tasks;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TimeController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		/// <summary>
		/// Returns a list of TaskMonthView objects for the specified year and month.
		/// If year or month are not provided, it defaults to the current year and month.
		/// The filteredBy parameter allows filtering tasks by their status (active, archived, or all).
		/// </summary>
		/// <param name="year"></param>
		/// <param name="month"></param>
		/// <param name="filteredBy"></param>
		/// <returns></returns>
		[HttpGet("times")]
		public ActionResult<List<TaskMonthView>> GetMonthTimes(
			[FromQuery] int year = 0,
			[FromQuery] int month = 0,
			[FromQuery] TaskFilteredBy filteredBy = TaskFilteredBy.All
		)
		{
			var userId = session.UserId;

			// Get the current date and time.
			DateTime now = DateTime.Now;

			// If year or month are not provided, use the current year and month.
			if (year == 0)
			{
				year = now.Year;
			}

			if (month == 0)
			{
				month = now.Month;
			}

			DateTime firstDayOfMonth = new(year, month, 1);
			DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

			// console log first and last
			List<TaskMonthView> taskViews = [];
			List<TaskMonthView> completeTaskViews = [];

			var allTasks = db
				.Tasks.Where(task =>
					task.TaskMembers.Any(user => user.User.Id == userId)
					&& db.TaskMonthMappings.Any(map =>
						map.TaskId == task.Id
						&& map.UserId == userId
						&& map.Month == firstDayOfMonth.Month
						&& map.Year == firstDayOfMonth.Year
					)
				)
				.Include(task =>
					task.Times.Where(time =>
						time.UserId == userId
						&& time.Date >= firstDayOfMonth
						&& time.Date <= lastDayOfMonth
						&& time.Minutes != 0
					)
				)
				.Include(task => task.Favourites.Where(f => f.UserId == userId))
				.ToList();

			allTasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(f => f.UserId == userId);
				switch (filteredBy)
				{
					case TaskFilteredBy.Active:
						if (task.EndDate == null)
							taskViews.Add(task.ToTaskMonthView(isFavourite));
						break;
					case TaskFilteredBy.Archived:
						if (task.EndDate != null)
							taskViews.Add(task.ToTaskMonthView(isFavourite));
						break;
					default:
						taskViews.Add(task.ToTaskMonthView(isFavourite));
						break;
				}
			});

			// Add empty timeviews where no times are reported.
			foreach (var taskView in taskViews)
			{
				var existingDates = taskView.Times.Select(t => t.Date.Day).ToHashSet();

				// Add entries with 0 minutes for all missing days in the month
				for (int day = 1; day <= lastDayOfMonth.Day; day++)
				{
					if (!existingDates.Contains(day))
					{
						var date = new DateTime(year, month, day);
						taskView.Times.Add(
							new TimeView
							{
								Id = $"{date:yyyy-MM-dd}-{userId}-{taskView.Id}",
								UserId = userId.ToString(),
								TaskId = taskView.Id,
								Date = date,
								Minutes = "",
							}
						);
					}
				}

				// Sort by date
				taskView.Times = taskView.Times.OrderBy(t => t.Date).ToList();

				completeTaskViews.Add(taskView);
			}

			return Ok(completeTaskViews);
		}

		/// <summary>
		/// Saves the times for the tasks in the provided list of TaskMonthView objects.
		/// It updates existing time entries or creates new ones based on the provided data.
		/// </summary>
		/// <param name="taskMonthViews"></param>
		/// <returns></returns>

		[HttpPost("times")]
		public ActionResult<List<TaskMonthView>> SaveMonthTimes(
			[FromBody] List<TaskMonthView> taskMonthViews
		)
		{
			var userId = session.UserId;

			foreach (var taskMonthView in taskMonthViews)
			{
				var task = db.Tasks.FirstOrDefault(t => t.Id == Guid.Parse(taskMonthView.Id));

				if (task == null)
				{
					return BadRequest($"Task with id {taskMonthView.Id} not found");
				}

				foreach (var timeView in taskMonthView.Times)
				{
					// Set default value for minutes if it's empty
					timeView.Minutes = string.IsNullOrEmpty(timeView.Minutes)
						? "00:00"
						: timeView.Minutes;

					// Convert HH:MM format to minutes
					string[] timeParts = timeView.Minutes.Split(':');
					int hours = int.Parse(timeParts[0]);
					int minutes = int.Parse(timeParts[1]);
					int totalMinutes = (hours * 60) + minutes;

					// Check if a time entry already exists for this user, task and date
					var existingTime = db.Times.FirstOrDefault(t =>
						t.UserId == userId
						&& t.TaskId == Guid.Parse(taskMonthView.Id)
						&& t.Date.Date == timeView.Date.Date
					);

					if (existingTime != null)
					{
						// Update existing time entry
						existingTime.Minutes = totalMinutes;
					}
					else if (totalMinutes > 0)
					{
						// Create new time entry
						db.Times.Add(
							new Time
							{
								UserId = userId,
								TaskId = Guid.Parse(taskMonthView.Id),
								Date = timeView.Date.Date,
								Minutes = totalMinutes,
							}
						);
					}
				}
			}

			db.SaveChanges();

			// Return the updated data
			return GetMonthTimes(
				taskMonthViews.First().Times.First().Date.Year,
				taskMonthViews.First().Times.First().Date.Month
			);
		}

		/// <summary>
		/// Returns a list of TimeDataMonth objects for the specified year.
		/// If the userId is not provided, it defaults to the current user's ID from the session.
		/// </summary>
		/// <param name="year"></param>
		/// <param name="userId"></param>
		/// <returns></returns>
		[HttpGet("times/{year}")]
		public async Task<ActionResult<List<TimeDataMonth>>> GetTimeDataYear(
			string year,
			[FromQuery] Guid? userId = null
		)
		{
			if (!int.TryParse(year, out int parsedYear))
			{
				return BadRequest("Invalid year format.");
			}
			// Assign userId based on the provided liuId or session.UserId
			if (userId == null)
			{
				Console.WriteLine($"LiuId: {userId}");
				userId = session.UserId;
			}

			//Return total hours for all task the user is in -for each month that year
			var times = await db
				.Times.Where(t => t.UserId == userId && t.Date.Year == parsedYear)
				.ToListAsync();

			var timeDataMonths = times
				.GroupBy(t => new { t.Date.Year, t.Date.Month })
				.Select(g =>
				{
					int totalMinutes = g.Sum(t => t.Minutes);
					int hours = totalMinutes / 60;
					int minutes = totalMinutes % 60;

					return new TimeDataMonth
					{
						UserId = userId.ToString(),
						TotalTimeHours = hours,
						TotalTimeMinutes = minutes,
						Year = g.Key.Year,
						Month = g.Key.Month,
					};
				})
				.ToList();

			var existingmonths = timeDataMonths.Select(td => td.Month).ToHashSet();
			for (int month = 1; month <= 12; month++)
			{
				if (existingmonths.Contains(month))
				{
					continue;
				}

				timeDataMonths.Add(
					new TimeDataMonth
					{
						UserId = userId.ToString(),
						TotalTimeHours = 0,
						TotalTimeMinutes = 0,
						Year = parsedYear,
						Month = month,
					}
				);
			}
			return Ok(timeDataMonths.OrderBy(td => td.Month).ToList());
		}

		/// <summary>
		/// Returns a list of TimeDataMonth objects for the specified year and task.
		/// If the userId is not provided, it defaults to the current user's ID from the session.
		/// </summary>
		/// <param name="year"></param>
		/// <param name="taskId"></param>
		/// <param name="userId"></param>
		/// <returns></returns>

		[HttpGet("times/{year}/{taskId}")]
		public async Task<ActionResult<List<TimeDataMonth>>> GetTimeDataYearTask(
			string year,
			string taskId,
			[FromQuery] Guid? userId
		)
		{
			// Assign userId based on the provided liuId or session.UserId
			if (userId == null)
			{
				Console.WriteLine($"LiuId: {userId}");
				userId = session.UserId;
			}
			//If the user is not admin, return unauthorized
			else if (session.Role != Role.Admin)
			{
				return Unauthorized("Is not admin!");
			}

			if (!int.TryParse(year, out int parsedYear))
			{
				return BadRequest("Invalid year format.");
			}

			//Return total hours for the task that matches the id,-for each month that year
			if (!Guid.TryParse(taskId, out Guid parsedTaskId))
			{
				return BadRequest("Invalid task ID format.");
			}

			var times = await db
				.Times.Where(t =>
					t.UserId == userId && t.TaskId == parsedTaskId && t.Date.Year == parsedYear
				)
				.ToListAsync();

			var timeDataMonths = times
				.GroupBy(t => new { t.Date.Year, t.Date.Month })
				.Select(g =>
				{
					int totalMinutes = g.Sum(t => t.Minutes);
					int hours = totalMinutes / 60;
					int minutes = totalMinutes % 60;

					return new TimeDataMonth
					{
						UserId = userId.ToString(),
						TaskId = parsedTaskId.ToString(),
						TotalTimeHours = hours,
						TotalTimeMinutes = minutes,
						Year = g.Key.Year,
						Month = g.Key.Month,
					};
				})
				.ToList();

			var existingmonths = timeDataMonths.Select(td => td.Month).ToHashSet();
			for (int month = 1; month <= 12; month++)
			{
				if (existingmonths.Contains(month))
				{
					continue;
				}

				timeDataMonths.Add(
					new TimeDataMonth
					{
						UserId = userId.ToString(),
						TaskId = parsedTaskId.ToString(),
						TotalTimeHours = 0,
						TotalTimeMinutes = 0,
						Year = parsedYear,
						Month = month,
					}
				);
			}
			return Ok(timeDataMonths.OrderBy(td => td.Month).ToList());
		}

		/// <summary>
		/// Returns a list of TaskView objects for tasks that the user is a member of,
		/// but are not mapped to the specified month and year.
		/// </summary>
		/// <param name="year"></param>
		/// <param name="month"></param>
		/// <param name="search"></param>
		/// <param name="count"></param>
		/// <returns></returns>

		[HttpGet("times/taskSearch")]
		public async Task<ActionResult<List<TaskView>>> TimesTaskSearch(
			[FromQuery] int year,
			[FromQuery] int month,
			[FromQuery] string search = "",
			[FromQuery] int count = 10
		)
		{
			// it should find any tasks that the user is a member of but they are not mapped to the month and year
			// and the task name or activity name contains the search string

			var userId = session.UserId;
			var today = DateTime.Today;

			var tasks = await db
				.Tasks.Include(task => task.TaskMembers)
				.Include(task => task.Favourites.Where(f => f.UserId == userId))
				.ThenInclude(tm => tm.User)
				.Where(task =>
					task.TaskMembers.Any(user => user.User.Id == userId)
					&& !db.TaskMonthMappings.Any(map =>
						map.TaskId == task.Id
						&& map.UserId == userId
						&& map.Month == month
						&& map.Year == year
					)
					&& (
						EF.Functions.Like(task.Name, $"%{search}%")
						|| EF.Functions.Like(task.Activity, $"%{search}%")
					)
				)
				// Create a priority order: 1=Active Favorites, 2=Active Non-Favorites, 3=Archived Favorites, 4=Archived Non-Favorites
				.OrderBy(task =>
					task.Favourites.Any(f => f.UserId == userId) && task.EndDate == null ? 1
					: // Active favorites
					!task.Favourites.Any(f => f.UserId == userId) && task.EndDate == null ? 2
					: // Active non-favorites
					task.Favourites.Any(f => f.UserId == userId)
					&& task.EndDate != null
					&& task.EndDate <= today
						? 3
					: // Archived favorites
					4 // Archived non-favorites
				)
				.ThenBy(task => task.Name) // Sort by name within each priority group
				.Take(count)
				.ToListAsync();

			List<TaskView> taskViews = [];
			tasks.ForEach(task =>
			{
				bool isFavourite = task.Favourites.Any(f => f.UserId == userId);
				taskViews.Add(task.ToTaskView(isFavourite, true));
			});

			return Ok(taskViews);
		}

		////--------------------------Admin view reported times--------------------------//
		/*[HttpGet("admin/times/{year}")]
		// För varje task (som har med all info om task), visa total
		// arbetad tid som alla arbetare redovisat detta år
		// och total tid per månad detta år.
		//retur en lista av task, som för varje task har en lista med total tid och tid varje månad.
		public async Task<ActionResult<List<TaskMonthAdminData>>> GetMonthTimesAdmin(string year)
		{
			if (session.Role == Role.User)
			{
				return BadRequest("Unauthorized user");
			}
			if (!int.TryParse(year, out int parsedYear))
			{
				return BadRequest("Invalid year format.");
			}

			//Get all the reported time for this year
			var allTime = await db
				.Time.Where(t => t.Date.Year == parsedYear)
				.GroupBy(t => new
				{
					t.TaskId,
					Year = t.Date.Year,
					Month = t.Date.Month,
				})
				.Select(g => new
				{
					TaskId = g.Key.TaskId,
					Year = g.Key.Year,
					Month = g.Key.Month,
					TotalMins = g.Sum(t => t.Minutes),
				})
				.ToListAsync();
		}*/
	}
}
