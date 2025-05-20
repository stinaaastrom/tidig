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
		/*
		[Fact]
		// Tests if getting users
		public async System.Threading.Tasks.Task GetReportTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "tester1" };
			await db.Users.AddAsync(user);
			var reportController = new ReportController(
				db,
				new SessionContext()
				{
					UserId = user.Id,
					LiuId = user.LiuId,
					Role = Role.Admin,
				}
			);

			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "414" },
				new() { Name = "Task3", Activity = "4526" },
				new() { Name = "Task4", Activity = "1326" },
				new() { Name = "Task5", Activity = "1556" },
				new() { Name = "Task6", Activity = "1426" },
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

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
					UserId = users[1].Id,
					TaskId = tasks[2].Id,
					Year = 2023,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[3].Id,
					Year = 2024,
					Month = 4,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[4].Id,
					Year = 2025,
					Month = 2,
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
		}
*/
		[Fact]
		// Tests if you get the right users and their times for one specific year
		public async System.Threading.Tasks.Task GetUsersReportTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "admintester1", AccountId = "tester1" };
			await db.Users.AddAsync(user);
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
			//Should only return one user for 2024
			Assert.Single(reportRows);
			var reportRow = reportRows.First();
			Assert.Equal(users[1].LiuId, reportRow.Name);

			//Time should only be reported for 120 min January
			var jan = reportRows.First().Values.FirstOrDefault(v => v.Month == Month.January);
			Assert.NotNull(jan);
			Assert.Equal(120, jan.Minutes);

			foreach (var row in reportRows)
			{
				foreach (var monthVal in row.Values.Where(v => v.Month != Month.January))
				{
					Assert.Equal(0, monthVal.Minutes);
				}
			}
		}

		[Fact]
		// Tests if getting users
		public async System.Threading.Tasks.Task GetReportTest()
		{
			using var db = new TrsDb().Context;
			var user = new User { LiuId = "admintester1", AccountId = "tester1Admin" };
			await db.Users.AddAsync(user);
			var reportController = new ReportController(
				db,
				new SessionContext()
				{
					UserId = user.Id,
					LiuId = user.LiuId,
					Role = Role.Admin,
				}
			);

			List<User> users =
			[
				new() { LiuId = "tester1", AccountId = "tester1" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "414" },
				new() { Name = "Task3", Activity = "4526" },
				new() { Name = "Task4", Activity = "1326" },
				new() { Name = "Task5", Activity = "1556" },
				new() { Name = "Task6", Activity = "1426" },
			];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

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
					UserId = users[1].Id,
					TaskId = tasks[2].Id,
					Year = 2023,
					Month = 4,
				},
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[3].Id,
					Year = 2024,
					Month = 4,
				},
				new()
				{
					UserId = users[1].Id,
					TaskId = tasks[4].Id,
					Year = 2025,
					Month = 2,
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
		}

		[Fact]
		// Tests if you get the right users and their times for one specific year
		public async System.Threading.Tasks.Task GetUsersReportNotAdminTest()
		{
			using var db = new TrsDb().Context;

			var user = new User { LiuId = "usertester1", AccountId = "tester1User" };
			await db.Users.AddAsync(user);
			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.User,
			};

			List<User> users = [new() { LiuId = "tester1", AccountId = "testerreport3" }];

			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks = [new() { Name = "Task1", Activity = "123" }];
			await db.Tasks.AddRangeAsync(tasks);
			await db.SaveChangesAsync();

			tasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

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
			];
			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);

			List<Time> newTimes =
			[
				new()
				{
					UserId = users[0].Id,
					TaskId = tasks[0].Id,
					Date = DateTime.Parse("2025-04-29"),
					Minutes = 80,
				},
			];
			await db.Times.AddRangeAsync(newTimes);
			await db.SaveChangesAsync();

			var reportController = new ReportController(db, sessionContext);

			var year = 2025;
			var excludeEmpty = false;

			var result = await reportController.GetUsersReport(year, excludeEmpty);
			// Check of OK-result
			var okResult = Assert.IsType<OkObjectResult>(result.Result);
			// Get data from result

			// This user is not admin, since they have no time reported, an empty list should be returned.
			var reportRows = Assert.IsType<List<ReportRow<UserView>>>(okResult.Value);
			Assert.Single(reportRows);
			Assert.Equal("usertester1", reportRows.First().Name);
			var row = Assert.Single(reportRows); // vi vet att det bara finns en rad

			foreach (var monthValue in row.Values)
			{
				Assert.Equal(0, monthValue.Minutes); // kontrollerar att alla månader har 0 minuter
			}
		}
	}
}
