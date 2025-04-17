using backend.src.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Tests.src.Models
{
	public class ToTaskViewTest
	{
		[Fact]
		public async System.Threading.Tasks.Task Test1()
		{
			using var trsDb = new TrsDb();
			var db = trsDb.Context;

			User[] users = [new User() { LiuId = "liuid1" }, new User() { LiuId = "liuid2" }];

			await db.User.AddRangeAsync(users);

			var taskName = "Cool Task";
			var startDate = DateTime.Now.AddDays(-1);

			await db.Task.AddAsync(
				new backend.src.Models.Task()
				{
					Activity = "12345",
					Name = taskName,
					StartDate = DateTime.Now,
					Users = users,
				}
			);

			await db.SaveChangesAsync();

			var task = await db
				.Task.Include(task => task.Users)
				.Where(task => task.Activity == "12345")
				.FirstOrDefaultAsync();

			Assert.NotNull(task);

			var taskView = task.ToTaskView();

			Assert.Equal(2, taskView.Users.Count);
			Assert.Equal(taskName, taskView.Name);
			Assert.Equal(backend.src.Models.TaskStatus.Active, taskView.Status);
		}
	}
}
