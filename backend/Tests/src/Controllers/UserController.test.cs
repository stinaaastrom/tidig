using System.Runtime.ConstrainedExecution;
using backend.src.Models;
using backend.src.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;

	public class RemoveFavouriteTest
	{
		[Fact]
		// Tests if trying to remove a favourite with taskId = Guid.Empty fails
		public async System.Threading.Tasks.Task EmptyTaskId()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = Guid.Empty };

			var result = await userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		// Tests if trying to remove a favourite with non existant task fails
		public async System.Threading.Tasks.Task RandomTaskId()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var favouriteCreation = new FavouriteCreation { TaskId = Guid.NewGuid() };

			var result = await userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		// Tests if trying to remove a favourite with a session user that does not exist fails
		public async System.Threading.Tasks.Task SessionUserIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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

			var result = await userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		// Tests if trying to remove a that does not exist fails
		public async System.Threading.Tasks.Task NoFavoriteFound()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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

			var result = await userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		// Tests if remove a favourite works
		public async System.Threading.Tasks.Task Good()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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

			var result = await userController.RemoveFavourite(favouriteCreation);

			Assert.NotNull(result);
			Assert.IsType<OkResult>(result);
		}
	}

	public class AddFavouriteTest
	{
		[Fact]
		// Tests if favouriting with the task id being empty fails
		public async System.Threading.Tasks.Task AddFavouriteNoTask()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];

			await db.Users.AddRangeAsync(users);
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
		// Tests if favouriting a task where the session user does not exist
		public async System.Threading.Tasks.Task SessionUserIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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
		// Tests if favouriting a task that does not exist fails
		public async System.Threading.Tasks.Task TaskIdRandom()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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
		// Tests fully adding a favourite
		public async System.Threading.Tasks.Task AddFavourite()
		{
			using var db = new TrsDb().Context;

			List<User> users = [new() { LiuId = "tester", AccountId = "tester" }];
			await db.Users.AddRangeAsync(users);

			List<TrsTask> tasks =
			[
				new() { Name = "Task1", Activity = "5982" },
				new() { Name = "Task2", Activity = "1526" },
			];
			await db.Tasks.AddRangeAsync(tasks);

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

			// Jakob - Det borde inte faila bara för att det redan finns en favorit.
			// Assert.NotNull(result3);
			// Assert.IsType<BadRequestResult>(result3);
		}
	}

	public class GetUserListTest
	{
		[Fact]
		// Tests if getting users with empty search works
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

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUserList(count: 10, search: "");

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var userViews = okResult.Value as List<UserView>;
			Assert.NotNull(userViews);

			Assert.Equal(5, userViews.Count);
		}

		[Fact]
		// Tests if the search function works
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

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUserList(count: 10, search: "cool");

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var userViews = okResult.Value as List<UserView>;
			Assert.NotNull(userViews);

			Assert.Equal(3, userViews.Count);
		}

		// [Fact]
		// // Tests if setting the taskId removes users in that task
		// public async System.Threading.Tasks.Task TaskIdSet()
		// {
		// 	using var db = new TrsDb().Context;

		// 	List<User> users =
		// 	[
		// 		new() { LiuId = "tester", AccountId = "tester" },
		// 		new() { LiuId = "tester2", AccountId = "tester2" },
		// 		new() { LiuId = "cool", AccountId = "cool" },
		// 		new() { LiuId = "cool2", AccountId = "cool2" },
		// 		new() { LiuId = "cool3", AccountId = "cool3" },
		// 	];

		// 	TrsTask task = new() { Name = "Real Work", Activity = "1234" };

		// 	await db.Tasks.AddAsync(task);
		// 	await db.Users.AddRangeAsync(users);

		// 	task.TaskMembers.Add(new() { UserId = users[0].Id, TaskId = task.Id });
		// 	task.TaskMembers.Add(new() { UserId = users[1].Id, TaskId = task.Id });

		// 	await db.SaveChangesAsync();

		// 	var sessionContext = new SessionContext()
		// 	{
		// 		UserId = users[0].Id,
		// 		LiuId = users[0].LiuId,
		// 		Role = Role.Admin,
		// 	};

		// 	var userController = new backend.src.Controllers.UserController(db, sessionContext);

		// 	var result = await userController.GetUserList(count: 10, search: "", taskId: task.Id);

		// 	Assert.NotNull(result);
		// 	var okResult = result.Result as OkObjectResult;
		// 	Assert.NotNull(okResult);
		// 	var userViews = okResult.Value as List<UserView>;
		// 	Assert.NotNull(userViews);

		// 	Assert.Equal(3, userViews.Count);
		// }
	}

	public class GetUserTest
	{
		[Fact]
		// Tests if specifying a user returns the user
		public async System.Threading.Tasks.Task GoodStatic()
		{
			using var db = new TrsDb().Context;
			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUser(users[1].Id);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userView = okResult.Value as UserView;
			Assert.NotNull(userView);

			Assert.Equal(users[1].Id, userView.Id);
			Assert.Equal("tester2", userView.LiuId);
		}

		[Fact]
		// Tests with userId = Guid.Empty returns the user of the current session
		public async System.Threading.Tasks.Task GoodEmpty()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = user.Id,
				LiuId = user.LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.GetUser(userId: Guid.Empty);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userView = okResult.Value as UserView;
			Assert.NotNull(userView);

			Assert.Equal(user.Id, userView.Id);
			Assert.Equal("tester", userView.LiuId);
		}

		[Fact]
		// Tests if trying to get a user not in the database returns bad result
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

	public class UpdateUserTest
	{
		[Fact]
		// Tests if editing a user works
		public async System.Threading.Tasks.Task GoodEdit()
		{
			using var db = new TrsDb().Context;
			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new()
				{
					LiuId = "tester2",
					AccountId = "tester2",
					EmploymentPercentage = 100,
					Email = "two@tester.com",
					Name = "Tester Guy",
				},
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var liuid = "othertester";
			var email = "other@tester.com";
			var employmentPercentage = 90;
			var name = "Test Testsson";

			var result = await userController.UpdateUser(
				new()
				{
					Id = users[1].Id,
					LiuId = liuid,
					Email = email,
					EmploymentPercentage = employmentPercentage,
					Name = name,
				}
			);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);

			var userView = okResult.Value as UserView;
			Assert.NotNull(userView);

			Assert.Equal(users[1].Id, userView.Id);
			Assert.Equal(liuid, userView.LiuId);
			Assert.Equal(email, userView.Email);
			Assert.Equal(employmentPercentage, userView.EmploymentPercentage);
			Assert.Equal(name, userView.Name);
		}

		[Fact]
		// Tests if specifying a user returns the user
		public async System.Threading.Tasks.Task UserIdEmpty()
		{
			using var db = new TrsDb().Context;
			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.UpdateUser(new() { Id = Guid.Empty });

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result.Result);
		}

		[Fact]
		// Tests if specifying a user returns the user
		public async System.Threading.Tasks.Task UserNull()
		{
			using var db = new TrsDb().Context;
			List<User> users =
			[
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			];

			await db.Users.AddRangeAsync(users);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				UserId = users[0].Id,
				LiuId = users[0].LiuId,
				Role = Role.Admin,
			};

			var userController = new backend.src.Controllers.UserController(db, sessionContext);

			var result = await userController.UpdateUser(new() { Id = Guid.NewGuid() });

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result.Result);
		}
	}
}
