using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TimeController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpGet("times")]
		public ActionResult<List<TaskMonthView>> GetMonthTimes(
			[FromQuery] int year = 0,
			[FromQuery] int month = 0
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
				.Task.Where(task =>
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
				.ToList();

			allTasks.ForEach(task =>
			{
				taskViews.Add(task.ToTaskMonthView());
			});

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

		[HttpPost("times")]
		public ActionResult<List<TaskMonthView>> SaveMonthTimes(
			[FromBody] List<TaskMonthView> taskMonthViews
		)
		{
			var userId = session.UserId;

			foreach (var taskMonthView in taskMonthViews)
			{
				var task = db.Task.FirstOrDefault(t => t.Id == Guid.Parse(taskMonthView.Id));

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
					var existingTime = db.Time.FirstOrDefault(t =>
						t.UserId == userId
						&& t.TaskId == Guid.Parse(taskMonthView.Id)
						&& t.Date.Date == timeView.Date.Date
					);

					if (existingTime != null)
					{
						// Update existing time entry
						existingTime.Minutes = totalMinutes;
					}
					else
					{
						// Create new time entry
						db.Time.Add(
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
	}
}
