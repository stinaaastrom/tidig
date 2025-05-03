namespace backend.Tests.src.Controllers
{
	using backend.src.Models;
	using backend.src.Services;
	using Microsoft.AspNetCore.Mvc;
	using Microsoft.EntityFrameworkCore;
	using TrsTask = backend.src.Models.Task;

	public class GetTimesTest
	{
		// [Fact]
		// public async System.Threading.Tasks.Task GetCurrentMonthsTimes()
		// {
		// 	using var db = new TrsDb().Context;

		// 	List<User> users = [new() { LiuId = "tester1", AccountId = "tester1" }];

		// 	await db.User.AddRangeAsync(users);

		// 	List<TrsTask> tasks =
		// 	[
		// 		new() { Name = "Task1", Activity = "5982" },
		// 		new() { Name = "Task2", Activity = "1526" },
		// 	];
		// 	await db.Task.AddRangeAsync(tasks);

		// 	tasks[0]
		// 		.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

		// 	DateTime today = DateTime.Today;
		// 	List<TaskMonthMapping> taskMonthMappings =
		// 	[
		// 		new()
		// 		{
		// 			UserId = users[0].Id,
		// 			TaskId = tasks[0].Id,
		// 			Year = 0,
		// 			Month = 0,
		// 		},
		// 	];
		// 	await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);

		// 	List<Time> newTimes =
		// 	[
		// 		new()
		// 		{
		// 			UserId = users[0].Id,
		// 			TaskId = tasks[0].Id,
		// 			Date = DateTime.Parse("2025-04-29"),
		// 			Minutes = 120,
		// 		},
		// 	];
		// 	await db.Time.AddRangeAsync(newTimes);

		// 	await db.SaveChangesAsync();

		// 	var sessionContext = new SessionContext()
		// 	{
		// 		UserId = users[0].Id,
		// 		LiuId = users[0].LiuId,
		// 		Role = Role.Admin,
		// 	};

		// 	var timeController = new backend.src.Controllers.TimeController(db, sessionContext);

		// 	var result = timeController.GetMonthTimes();
		// 	Assert.NotNull(result);
		// 	Assert.IsType<OkObjectResult>(result.Result);

		// 	var times = result.Value;
		// 	Assert.NotNull(times);
		// }
	}
}
