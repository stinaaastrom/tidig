using backend.src.Controllers;
using backend.src.Models;
using backend.src.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;
	using TrsTaskStatus = backend.src.Models.TaskStatus;

	public class ReportAllUsersTests
	{
		[Fact]
		// Tests if you get the right users and their times for one specific year
		public async System.Threading.Tasks.Task GetUsersReportTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "123" },
				new() { Name = "Task2", Activity = "456" },
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2025, // Current year and month
					Month = 4,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2023,
					Month = 3,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = DateTime.Parse("2025-04-29"),
					Minutes = 80,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = DateTime.Parse("2024-01-11"),
					Minutes = 120,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = false;

			var result = await reportController.GetUsersReport(year, excludeEmpty);
			// Check of OK-result
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			// Get data from result
			var reportRows = Assert.IsType<List<ReportRow<UserView>>>(okResult.Value);
			//Should return for 3 users
			Assert.Equal(3, reportRows.Count);

			//Check time right users
			var rowAdmin = reportRows.First(r => r.Name == user.LiuId);
			var rowUser1 = reportRows.First(r => r.Name == users[0].LiuId);
			var rowUser2 = reportRows.First(r => r.Name == users[1].LiuId);
			Assert.All(rowAdmin.Values, v => Assert.Equal(0, v.Minutes));
			Assert.All(rowUser1.Values, v => Assert.Equal(0, v.Minutes));

			var january = rowUser2.Values.First(v => v.Month == Month.January);
			Assert.Equal(120, january.Minutes);
			foreach (var monthvalue in rowUser2.Values.Where(v => v.Month != Month.January))
			{
				Assert.Equal(0, monthvalue.Minutes);
			}
		}

		// Same test as before but now if should filter out empty rows
		[Fact]
		// Tests if you get the right users and their times for one specific year
		public async System.Threading.Tasks.Task GetUsersReportFilterTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "123" },
				new() { Name = "Task2", Activity = "456" },
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2025,
					Month = 4,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2023,
					Month = 3,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = DateTime.Parse("2025-04-29"),
					Minutes = 80,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = DateTime.Parse("2024-01-11"),
					Minutes = 120,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = true;

			var result = await reportController.GetUsersReport(year, excludeEmpty);
			// Check of OK-result
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			// Get data from result
			var reportRows = Assert.IsType<List<ReportRow<UserView>>>(okResult.Value);

			Assert.Single(reportRows); // Only 1 user included
			Assert.Equal("tester2", reportRows[0].Name); // That user is tester2

			// Check the actual time values
			var january = reportRows[0].Values.First(v => v.Month == Month.January);
			Assert.Equal(120, january.Minutes);

			// All other months should be 0
			foreach (var mv in reportRows[0].Values.Where(v => v.Month != Month.January))
			{
				Assert.Equal(0, mv.Minutes);
			}
		}
	}

	public class ReportAllTasksTests
	{
		//Check so you get the existings tasks and the right total time
		[Fact]
		public async System.Threading.Tasks.Task GetReportTasksTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 11),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 12),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 13),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = false;
			var result = await reportController.GetTasksReport(year, "", excludeEmpty);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var report = Assert.IsType<List<ReportRow<TaskView>>>(okResult.Value);
			Assert.Equal(2, report.Count);

			var task0 = report.First(r => r.Name == "Task1");
			var task1 = report.First(r => r.Name == "Task2");

			//Get the time reported in january for the 2 tasks were checking.
			var january0 = task0.Values.First(v => v.Month == Month.January);
			var january1 = task1.Values.First(v => v.Month == Month.January);

			var okSum = 2700 + 2700;
			Assert.Equal(okSum, january0.Minutes);
			Assert.Equal(okSum, january1.Minutes);
			foreach (var r in report)
			{
				foreach (var mv in r.Values.Where(v => v.Month != Month.January))
				{
					Assert.Equal(0, mv.Minutes);
				}
			}
		}

		//The with filter excludeEmpty=true
		[Fact]
		public async System.Threading.Tasks.Task GetReportTasksFilterTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 11),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);
			var okSum = 2700 + 2700;
			var year = 2024;
			var excludeEmpty = true;
			var result = await reportController.GetTasksReport(year, "", excludeEmpty);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var report = Assert.IsType<List<ReportRow<TaskView>>>(okResult.Value);

			Assert.Single(report);
			var task = report.First();
			Assert.Equal("Task1", task.Name);

			var january = task.Values.First(v => v.Month == Month.January);
			Assert.Equal(okSum, january.Minutes);

			foreach (var mv in task.Values.Where(v => v.Month != Month.January))
			{
				Assert.Equal(0, mv.Minutes);
			}
		}
	}

	public class ReportUserTasksTests
	{
		//Check so you only see time for tasks for one user.
		[Fact]
		public async System.Threading.Tasks.Task GetReportUserTasksTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 11),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 12),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 13),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = false;
			var targetUser = users[0];

			var result = await reportController.GetUsersTaskReport(
				year,
				new List<Guid> { targetUser.Id },
				excludeEmpty
			);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var reports = Assert.IsType<List<EntityReport<UserView, TaskView>>>(okResult.Value);

			//User should only get one user and 2 tasks for that user
			Assert.Single(reports);
			var report = reports.First();
			Assert.Equal(targetUser.LiuId, report.Entity.LiuId);
			Assert.Equal(2, report.Rows.Count);

			foreach (var row in report.Rows)
			{
				var january = row.Values.FirstOrDefault(v => v.Month == Month.January);
				Assert.NotNull(january);
				Assert.Equal(2700, january.Minutes);

				foreach (var mv in row.Values.Where(v => v.Month != Month.January))
				{
					Assert.Equal(0, mv.Minutes);
				}
			}
		}

		//Check so the right error message displays when there is an invalid Id
		[Fact]
		public async System.Threading.Tasks.Task GetReportNoneUserTasksTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var reportController = new ReportController(db, sessionContext);

			var inValidUserId = Guid.NewGuid();
			var result = await reportController.GetUsersTaskReport(
				2025,
				new List<Guid> { inValidUserId },
				false
			);
			var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
			Assert.Equal("No users found with the provided IDs", notFoundResult.Value);
		}

		//Check so you only see time for tasks for one user, with filtrer excludeEmpty = true
		[Fact]
		public async System.Threading.Tasks.Task GetReportUserTasksFilterTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 11),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 13),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = true;
			var targetUser = users[0];

			var result = await reportController.GetUsersTaskReport(
				year,
				new List<Guid> { targetUser.Id },
				excludeEmpty
			);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var reports = Assert.IsType<List<EntityReport<UserView, TaskView>>>(okResult.Value);

			//User should only get one user and only 1 task for that user
			Assert.Single(reports);
			var report = reports.First();
			Assert.Equal(targetUser.LiuId, report.Entity.LiuId);

			Assert.Single(report.Rows);
			var task = report.Rows.First();
			Assert.Equal("Task1", task.Name);
			var okSum = 2700;
			var january = task.Values.FirstOrDefault(v => v.Month == Month.January);
			Assert.NotNull(january);
			Assert.Equal(okSum, january.Minutes);

			foreach (var mv in task.Values.Where(v => v.Month != Month.January))
			{
				Assert.Equal(0, mv.Minutes);
			}
		}
	}

	public class ReportTaskUsersTests
	{
		//Check so you only see time for tasks for one user.
		[Fact]
		public async System.Threading.Tasks.Task GetReportTaskUsersTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 11),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 12),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 13),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = false;
			var targetTask = tasks[0];

			var result = await reportController.GetTasksUserReport(
				year,
				new List<Guid> { targetTask.Id },
				excludeEmpty
			);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var reports = Assert.IsType<List<EntityReport<TaskView, UserView>>>(okResult.Value);

			//User should only get one task and 2 users for that specific task
			Assert.Single(reports);
			var report = reports.First();
			Assert.Equal("Task1", report.Entity.Name);
			Assert.Equal(2, report.Rows.Count);

			foreach (var row in report.Rows)
			{
				var january = row.Values.FirstOrDefault(v => v.Month == Month.January);
				Assert.NotNull(january);
				Assert.Equal(2700, january.Minutes);

				foreach (var mv in row.Values.Where(v => v.Month != Month.January))
				{
					Assert.Equal(0, mv.Minutes);
				}
			}
		}

		//Check so the right error message displays when there is an invalid Id
		[Fact]
		public async System.Threading.Tasks.Task GetReportNoneTaskUsersTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var reportController = new ReportController(db, sessionContext);

			var inValidTaskId = Guid.NewGuid();
			var result = await reportController.GetTasksUserReport(
				2025,
				new List<Guid> { inValidTaskId },
				false
			);
			var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
			Assert.Equal("No tasks found with the provided IDs", notFoundResult.Value);
		}

		//Check so you only see time for tasks (1 task) for one user with filter excludeEmpty = true
		[Fact]
		public async System.Threading.Tasks.Task GetReportTaskUsersFilterTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "AdminTester1" };
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};
			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			List<TrsTask> tasks =
			[
				new()
				{
					Name = "Task1",
					Activity = "123",
					StartDate = new DateTime(2024, 1, 1),
				},
				new()
				{
					Name = "Task2",
					Activity = "456",
					StartDate = new DateTime(2024, 1, 1),
				},
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });
			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[0].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[1].Id, TaskId = tasks[1].Id });
			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[1].Id });
			await db.SaveChangesAsync();
			DateTime today = DateTime.Today;
			List<TaskMonthMapping> taskMonthMappings =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[0].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Year = 2024,
					Month = 1,
				},
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);
			await db.SaveChangesAsync();

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = new DateTime(2024, 1, 10),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 12),
					Minutes = 2700,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[1].Id,
					Date = new DateTime(2024, 1, 13),
					Minutes = 2700,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2024;
			var excludeEmpty = true;
			var targetTask = tasks[0];

			var result = await reportController.GetTasksUserReport(
				year,
				new List<Guid> { targetTask.Id },
				excludeEmpty
			);
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			var reports = Assert.IsType<List<EntityReport<TaskView, UserView>>>(okResult.Value);

			Assert.Single(reports);
			var report = reports.First();
			Assert.Equal("Task1", report.Entity.Name);
			Assert.Single(report.Rows);

			var tester1 = report.Rows.First();
			Assert.Equal("tester1", tester1.Name);

			var january = tester1.Values.FirstOrDefault(v => v.Month == Month.January);
			var okSum = 2700;
			Assert.NotNull(january);
			Assert.Equal(okSum, january.Minutes);

			foreach (var mv in tester1.Values.Where(v => v.Month != Month.January))
			{
				Assert.Equal(0, mv.Minutes);
			}
		}
	}
}
