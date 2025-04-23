using backend.src.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

// Test file for TaskController
namespace backend.src.Controllers
{
	public class TaskControllerTests
	{
		[Fact]
		public void RemoveTaskMemebers_ValidTaskMember_UserRemovedFromTask()
		{
			var options = new DbContextOptionsBuilder<TrsDbContext>()
				.UseSqlite("Data Source=:memory:")
				.Options;

			using (var context = new TrsDbContext(options))
			{
				context.Database.OpenConnection();

				context.Database.EnsureCreated();

				var debugController = new DebugController(context);

				var result = debugController.Seed() as OkObjectResult;

				Assert.NotNull(result);

				// find jakob
				var user = context.User.FirstOrDefault(u => u.LiuId == "jakob");
				Assert.NotNull(user);
			}
		}
	}
}
