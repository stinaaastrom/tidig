using backend.src.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;

	public class GetUsersTest
	{
		[Fact]
		public async System.Threading.Tasks.Task SearchAll()
		{
			using var db = new TrsDb().Context;

			List<User> users =
			[
				new() { LiuId = "tester" },
				new() { LiuId = "cool" },
				new() { LiuId = "cool2" },
				new() { LiuId = "cool3" },
				new() { LiuId = "tester2" },
			];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await taskController.GetUserList(count: 10, search: "");

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userViews = okResult.Value as List<UserView>;
			Assert.NotNull(userViews);

			Assert.Equal(5, userViews.Count);
		}
	}

	public class GetProfileTest
	{
        private TrsDb GetDb

		[Fact]
		public async System.Threading.Tasks.Task GoodStatic()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester" };

			await db.User.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await taskController.GetProfile(user.Id);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var profileView = okResult.Value as ProfileView;
			Assert.NotNull(profileView);

			Assert.Equal(user.Id, profileView.Id);
			Assert.Equal("tester", profileView.LiuId);
		}

		[Fact]
		public async System.Threading.Tasks.Task GoodEmpty()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester" };

			await db.User.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await taskController.GetProfile(Guid.Empty);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var profileView = okResult.Value as ProfileView;
			Assert.NotNull(profileView);

			Assert.Equal(user.Id, profileView.Id);
			Assert.Equal("tester", profileView.LiuId);
		}

		[Fact]
		public async System.Threading.Tasks.Task Bad()
		{
			using var db = new TrsDb().Context;

			var sessionContext = new SessionContext()
			{
				UserId = Guid.NewGuid(),
				LiuId = "notexist",
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await taskController.GetProfile(Guid.Empty);

			Assert.NotNull(result);

			var okResult = result.Result as BadRequestResult;
			Assert.NotNull(okResult);
		}
	}
}
