namespace backend.Tests.src.Controllers
{
	using backend.src.Controllers;
	using backend.src.Models;
	using backend.src.Services;
	using Microsoft.AspNetCore.Mvc;
	using TrsTask = backend.src.Models.Task;

	public class GetTimesTest
	{
		[Fact]
		public async System.Threading.Tasks.Task GetMonthTimes2025april()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester1", AccountId = "tester1" }];

			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Babysitting", Activity = "414" },
				new() { Name = "Hehe", Activity = "4526" },
				new() { Name = "OOh", Activity = "1326" },
				new() { Name = "ASH", Activity = "1556" },
				new() { Name = "YOOO", Activity = "1426" },
			];
			await db.Tasks.AddRangeAsync(tasks);

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2025,
					Month = 5,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2025,
					Month = 3,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[2].Id,
					Year = 2024,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[3].Id,
					Year = 2025,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[4].Id,
					Year = 2026,
					Month = 4,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = DateTime.Parse("2025-04-29"),
					Minutes = 120,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};
			var timeController = new TimeController(db, sessionContext);

			var okResult =
				timeController.GetMonthTimes(year: 2025, month: 5).Result as OkObjectResult;
			// If BadRequest was returned, this will be null.
			Assert.NotNull(okResult);

			var taskMonthViews = okResult.Value as List<TaskMonthView>;
			Assert.NotNull(taskMonthViews);
			Assert.Single(taskMonthViews);

			// TODO: THIS IS TERRIBLE, PLEASE CHANGE Task.Id to Guid.
			Assert.Equal(tasks[0].Id.ToString(), taskMonthViews[0].Id);
		}

		/// <summary>
		/// Tests that when GetTimes() is called without specifying year and month arguments,
		/// the times for the current year and current month are returned
		/// </summary>
		/// <returns></returns>
		[Fact]
		public async System.Threading.Tasks.Task TestYearGenerates()
		{
			// Setup
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester1", AccountId = "tester1" }];

			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Babysitting", Activity = "414" },
				new() { Name = "Hehe", Activity = "4526" },
				new() { Name = "OOh", Activity = "1326" },
				new() { Name = "ASH", Activity = "1556" },
				new() { Name = "YOOO", Activity = "1426" },
			];
			await db.Tasks.AddRangeAsync(tasks);

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = DateTime.Now.Year, // Current year and month
					Month = DateTime.Now.Month,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2023,
					Month = 3,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[2].Id,
					Year = 2023,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[3].Id,
					Year = 2023,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[4].Id,
					Year = 2024,
					Month = 4,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = DateTime.Parse("2025-04-29"),
					Minutes = 120,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};
			var timeController = new TimeController(db, sessionContext);

			var okResult = timeController.GetMonthTimes().Result as OkObjectResult;
			// If BadRequest was returned, this will be null.
			Assert.NotNull(okResult);

			var taskMonthViews = okResult.Value as List<TaskMonthView>;
			Assert.NotNull(taskMonthViews);
			Assert.Single(taskMonthViews);

			// TODO: THIS IS TERRIBLE, PLEASE CHANGE Task.Id to Guid.
			Assert.Equal(tasks[0].Id.ToString(), taskMonthViews[0].Id);
		}
	}

	public class SaveMonthTimesTest
	{
		/// Test that we can give it a TimeView, and it correctly saves the time.
		[Fact]
		public async System.Threading.Tasks.Task SingleSimple()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "tester1", AccountId = "tester1" };
			await db.Users.AddAsync(user);

			var timeController = new TimeController(
				db,
				new SessionContext()
				{
					UserId = user.Id,
					LiuId = user.LiuId,
					Role = Role.User,
				}
			);

			var task = new Task { Name = "Task1", Activity = "5982" };
			await db.Tasks.AddAsync(task);
			await db.SaveChangesAsync();

			var timeView = new TimeView
			{
				Date = DateTime.Parse("2025-05-10T12:00"),
				Id = Guid.NewGuid().ToString(),
				Minutes = "7:30",
				TaskId = task.Id.ToString(),
				UserId = user.Id.ToString(),
			};

			timeController.SaveMonthTimes(
				[
					new TaskMonthView
					{
						Id = task.Id.ToString(),
						Activity = task.Activity,
						IsFavourite = false,
						Name = task.Name,
						StartDate = task.StartDate.ToString(),
						Status = TaskStatus.Active,
						Times = [timeView],
					},
				]
			);

			Assert.Equal(7 * 60 + 30, db.Times.First().Minutes);
		}
	}

	public class GetTimeDataYearTest
	{
		// Getting total hours for user in a month
		[Fact]
		public async System.Threading.Tasks.Task TotalHoursForUser()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "tester1", AccountId = "tester1" };
			await db.Users.AddAsync(user);

			var task = new Task { Name = "Task1", Activity = "5982" };
			await db.Tasks.AddAsync(task);

			await db.Times.AddAsync(
				new Time
				{
					UserId = user.Id,
					TaskId = task.Id,
					Minutes = 2 * 60 + 12,
					Date = DateTime.Parse("2025-05-10T12:00"),
				}
			);

			await db.SaveChangesAsync();

			var timeController = new TimeController(
				db,
				new SessionContext()
				{
					UserId = user.Id,
					LiuId = user.LiuId,
					Role = Role.User,
				}
			);

			var result = await timeController.GetTimeDataYear("2025");
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var timeDataMonths = okResult.Value as List<TimeDataMonth>;
			Assert.NotNull(timeDataMonths);

			Assert.Equal(12, timeDataMonths.Count);

			var timeDataMay = timeDataMonths[4];
			Assert.Equal(2, timeDataMay.TotalTimeHours);
			Assert.Equal(12, timeDataMay.TotalTimeMinutes);
		}
	}
}
