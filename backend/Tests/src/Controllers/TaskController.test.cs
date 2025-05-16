using backend.src.Models;
using backend.src.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;

	public class GetTasksTests
	{
		[Fact]
		public async System.Threading.Tasks.Task VerySimple()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			TrsTask[] newTasks =
			[
				new()
				{
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			newTasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = user.Id, TaskId = newTasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<Paginated<TaskView>> result = taskController.GetTaskList(
				userId: user.Id.ToString()
			);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Single(paginatedResult.Items);

			Assert.Equal(1, paginatedResult.TotalPages);
		}
	}

	public class AddTaskMemberTests
	{
		[Fact]
		public async System.Threading.Tasks.Task Single()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			TrsTask[] newTasks =
			[
				new()
				{
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<Paginated<TaskView>> result = taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, LiuId = user.LiuId }
			);

			Assert.IsType<OkResult>(result.Result);

			// TODO: Actulally assert result!
		}
	}
}
