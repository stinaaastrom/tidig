using backend.src.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;

	public class GetTasksTests
	{
		[Fact]
		public async System.Threading.Tasks.Task VerySimple()
		{
			using var trsDb = new TrsDb();
			var db = trsDb.Context;

			TrsTask[] newTasks =
			[
				new()
				{
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
				},
			];

			await db.Task.AddRangeAsync(newTasks);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = "tester",
				UserId = Guid.NewGuid(),
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			// Act
			var result = taskController.GetTaskList(page: 1, pageSize: 2);

			var okResult = result.Result as OkObjectResult;

			var paginatedResult = okResult.Value as Paginated<TaskView>;

			// Verify the data
			Assert.Equal(2, paginatedResult.Items.Count); // Check page size
			Assert.Equal(1, paginatedResult.TotalPages); // Check total count
		}
	}
}
