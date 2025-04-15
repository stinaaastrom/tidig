using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class TimeController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("times")]
		public ActionResult<List<TaskMonthView>> GetMonthTimes(
			[FromQuery] int year = 0,
			[FromQuery] int month = 0
		)
		{
			// Console.WriteLine("Running GetMonthTimes");
			// var userId = HttpContext.Items["UserId"] as string; // Correct retrieval
			var userId = HttpContext.Session.GetString("userId");

			if (userId == null)
			{
				Console.WriteLine("User is not logged in.");
				return Unauthorized(); // Or handle the case where the user is not logged in.
			}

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

			DateTime firstDayOfMonth = new DateTime(year, month, 1);
			DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

			// console log first and last
			List<TaskMonthView> taskViews = [];
			List<TaskMonthView> completeTaskViews = [];

			var allTasks = db
				.Task.Where(task =>
					task.Users.Any(user => user.Id == userId)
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
								UserId = userId,
								TaskId = taskView.Id,
								Date = date,
								Minutes = "00:00",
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
			var userId = HttpContext.Session.GetString("userId");

			if (userId == null)
			{
				return Unauthorized();
			}

			foreach (var taskMonthView in taskMonthViews)
			{
				var task = db.Task.FirstOrDefault(t => t.Id == taskMonthView.Id);

				if (task == null)
				{
					return BadRequest($"Task with id {taskMonthView.Id} not found");
				}

				foreach (var timeView in taskMonthView.Times)
				{
					// Skip entries with 00:00 time
					if (timeView.Minutes == "00:00")
					{
						continue;
					}

					// Convert HH:MM format to minutes
					string[] timeParts = timeView.Minutes.Split(':');
					int hours = int.Parse(timeParts[0]);
					int minutes = int.Parse(timeParts[1]);
					int totalMinutes = (hours * 60) + minutes;

					// Check if a time entry already exists for this user, task and date
					var existingTime = db.Time.FirstOrDefault(t =>
						t.UserId == userId
						&& t.TaskId == taskMonthView.Id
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
								TaskId = taskMonthView.Id,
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
