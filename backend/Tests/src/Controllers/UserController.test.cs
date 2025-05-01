using System.Runtime.ConstrainedExecution;
using backend.src.Models;
using backend.src.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;

	public class RemoveFavouriteTest
	{
		[Fact]
		public async System.Threading.Tasks.Task EmptyTaskId()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = Guid.Empty };

			var result = userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task RandomTaskId()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = Guid.NewGuid() };

			var result = userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task SessionUserIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = Guid.NewGuid(),
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = tasks[0].Id };

			var result = userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task NoFavoriteFound()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = tasks[1].Id };

			var result = userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task Good()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			tasks[1].Favourites.Add(new Favourite() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = tasks[1].Id };

			var result = userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<OkResult>(result);
		}
	}

	public class AddFavouriteTest
	{
		[Fact]
		public async System.Threading.Tasks.Task AddFavouriteNoTask()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = Guid.Empty };

			var result = await userController.AddFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task SessionUserIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = Guid.NewGuid(),
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);
			var favouriteCreation = new FavouriteCreation { TaskId = tasks[0].Id };
			var result = await userController.AddFavourite(favouriteCreation);
			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task TaskIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);
			var favouriteCreation = new FavouriteCreation { TaskId = Guid.NewGuid() };
			var result = await userController.AddFavourite(favouriteCreation);
			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task AddFavourite()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.User.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Task.AddRangeAsync(tasks);

			tasks[1]
				.TaskMembers.Add(new TaskMember() { UserId = users[0].Id, TaskId = tasks[0].Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			// Favorite a task you are not in
			var favouriteCreation1 = new FavouriteCreation { TaskId = tasks[0].Id };

			// Favorite a task you are in
			var favouriteCreation2 = new FavouriteCreation { TaskId = tasks[1].Id };

			// Favorite the same task twice
			var favouriteCreation3 = new FavouriteCreation { TaskId = tasks[1].Id };

			var result1 = await userController.AddFavourite(favouriteCreation1);
			var result2 = await userController.AddFavourite(favouriteCreation2);
			var result3 = await userController.AddFavourite(favouriteCreation2);

			Assert.NotNull(result1);
			Assert.IsType<OkResult>(result1);

			Assert.NotNull(result2);
			Assert.IsType<OkResult>(result2);

			Assert.NotNull(result3);
			Assert.IsType<BadRequestResult>(result3);
		}
	}

	public class GetUsersTest
	{
		[Fact]
		public async System.Threading.Tasks.Task SearchAll()
		{
			using var db = new TrsDb().Context;

			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "cool", AccountId = "cool" },
				new() { LiuId = "cool2", AccountId = "cool2" },
				new() { LiuId = "cool3", AccountId = "cool3" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUserList(
				count: 10,
				search: "",
				taskId: Guid.Empty
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var userViews = okResult.Value as List<UserView>;
			Assert.NotNull(userViews);

			Assert.Equal(5, userViews.Count);
		}

		[Fact]
		public async System.Threading.Tasks.Task SearchCool()
		{
			using var db = new TrsDb().Context;

			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "cool", AccountId = "cool" },
				new() { LiuId = "cool2", AccountId = "cool2" },
				new() { LiuId = "cool3", AccountId = "cool3" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.User.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUserList(
				count: 10,
				search: "cool",
				taskId: Guid.Empty
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var userViews = okResult.Value as List<UserView>;
			Assert.NotNull(userViews);

			Assert.Equal(3, userViews.Count);
		}
	}

	public class GetUserTest
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodStatic()
		{
			using var db = new TrsDb().Context;
			User user = new() { LiuId = "tester", AccountId = "tester" };

			await db.User.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUser(user.Id);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userView = okResult.Value as UserView;
			Assert.NotNull(userView);

			Assert.Equal(user.Id, userView.Id);
			Assert.Equal("tester", userView.LiuId);
		}

		[Fact]
		public async System.Threading.Tasks.Task GoodEmpty()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			await db.User.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUser(Guid.Empty);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userView = okResult.Value as UserView;
			Assert.NotNull(userView);

			Assert.Equal(user.Id, userView.Id);
			Assert.Equal("tester", userView.LiuId);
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

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUser(Guid.Empty);

			Assert.NotNull(result);

			var okResult = result.Result as BadRequestResult;
			Assert.NotNull(okResult);
		}
	}
}
