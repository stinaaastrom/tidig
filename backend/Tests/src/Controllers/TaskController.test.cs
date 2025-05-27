using backend.src.Models;
using backend.src.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Tests.src.Controllers
{
	using TrsTask = backend.src.Models.Task;
	using TrsTaskStatus = backend.src.Models.TaskStatus;

	public class PutTasksTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodTaskEdit()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			TaskEdit taskEdit = new()
			{
				TaskId = taskId,
				Name = "Cooler Task",
				StartDate = "2025-04-12",
				EndDate = "2025-04-13",
			};

			ActionResult<TaskView> result = await taskController.UpdateTask(taskEdit);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(taskEdit.Name, taskView.Name);
			Assert.Equal(taskEdit.StartDate, taskView.StartDate);
			Assert.Equal(taskEdit.EndDate, taskView.EndDate);
		}

		[Fact]
		public async System.Threading.Tasks.Task BadTaskEditWithoutTaskId()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			TaskEdit taskEdit = new()
			{
				TaskId = Guid.Empty,
				Name = "Cooler Task",
				StartDate = "2025-04-12",
				EndDate = "2025-04-13",
			};

			ActionResult<TaskView> result = await taskController.UpdateTask(taskEdit);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.Null(okResult);
		}

		[Fact]
		public async System.Threading.Tasks.Task GoodTaskEditWithoutActivityOrEnddate()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			TaskEdit taskEdit = new()
			{
				TaskId = taskId,
				Name = "Cooler Task",
				Activity = "54321",
				StartDate = "2025-04-12",
			};

			ActionResult<TaskView> result = await taskController.UpdateTask(taskEdit);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(taskEdit.Name, taskView.Name);
			Assert.Equal(taskEdit.StartDate, taskView.StartDate);
			Assert.Equal("", taskView.EndDate);
		}
	}

	public class PostTasksTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodTaskCreationSingleFixedDateNoMembers()
		{
			using var db = new TrsDb().Context;
			User user = new() { LiuId = "tester", AccountId = "tester" };

			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			TaskCreation taskCreation = new()
			{
				Activity = "12345",
				Name = "Cool Task",
				StartDate = "2025-04-12",
			};

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.CreateTask(taskCreation);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(taskCreation.Activity, taskView.Activity);
			Assert.Equal(taskCreation.Name, taskView.Name);
			Assert.Equal(taskCreation.StartDate, taskView.StartDate);
			Assert.Equal("", taskView.EndDate);
			Assert.Equal(TrsTaskStatus.Active, taskView.Status);
		}

		[Fact]
		public async System.Threading.Tasks.Task GoodTaskCreationSingleNoDateWithMembers()
		{
			using var db = new TrsDb().Context;
			User user = new() { LiuId = "tester", AccountId = "tester" };

			await db.Users.AddAsync(user);

			List<string> liuIds = new() { "member1", "member2" };
			foreach (string liuId in liuIds)
			{
				await db.Users.AddAsync(new User() { LiuId = liuId, AccountId = liuId });
			}

			await db.SaveChangesAsync();

			TaskCreation taskCreation = new()
			{
				Activity = "12345",
				Name = "Cool Task",
				LiuIds = liuIds,
			};

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.CreateTask(taskCreation);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(taskCreation.Activity, taskView.Activity);
			Assert.Equal(taskCreation.Name, taskView.Name);
			Assert.Equal(DateTime.Today.ToString("yyyy-MM-dd"), taskView.StartDate);
			Assert.Equal("", taskView.EndDate);
			Assert.Equal(TrsTaskStatus.Active, taskView.Status);
			Assert.Equal(2, taskView.Users.Count);
			Assert.Contains(taskView.Users, u => u.LiuId == liuIds[0]);
			Assert.Contains(taskView.Users, u => u.LiuId == liuIds[1]);
		}
	}

	public class GetTaskTest
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodGetTask()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.GetTask(taskId);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(newTask.Activity, taskView.Activity);
			Assert.Equal(newTask.Name, taskView.Name);
			Assert.Equal(newTask.StartDate.ToString("yyyy-MM-dd"), taskView.StartDate);
			Assert.Equal("", taskView.EndDate);
		}

		[Fact]
		public async System.Threading.Tasks.Task GoodGetTaskWithEnddateAndMembers()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();

			List<TaskMember> members = [new TaskMember() { UserId = user.Id, TaskId = taskId }];

			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
				EndDate = DateTime.Now.AddDays(1),
			};

			newTask.TaskMembers = members;

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.GetTask(taskId);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var taskView = okResult.Value as TaskView;
			Assert.NotNull(taskView);
			Assert.Equal(newTask.Activity, taskView.Activity);
			Assert.Equal(newTask.Name, taskView.Name);
			Assert.Equal(newTask.StartDate.ToString("yyyy-MM-dd"), taskView.StartDate);
			Assert.Equal(newTask.EndDate?.ToString("yyyy-MM-dd"), taskView.EndDate);
			Assert.Single(taskView.Users);
		}

		[Fact]
		public async System.Threading.Tasks.Task EmptyGuidTest()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.GetTask(Guid.Empty);
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.Null(okResult);
		}

		[Fact]
		public async System.Threading.Tasks.Task RandomGuidTest()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask newTask = new()
			{
				Id = taskId,
				Activity = "12345",
				Name = "Cool Task",
				StartDate = DateTime.Now,
				TaskMembers = [],
			};

			await db.Tasks.AddRangeAsync(newTask);
			await db.Users.AddAsync(user);
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			ActionResult<TaskView> result = await taskController.GetTask(Guid.NewGuid());
			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.Null(okResult);
		}
	}

	public class GetTasksTests
	{
		// Tests that session liuid is used if liuid is null
		[Fact]
		public async System.Threading.Tasks.Task LiuIdNullSingleTask()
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

			ActionResult<Paginated<TaskView>> result = await taskController.GetTaskList();

			Assert.NotNull(result);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Single(paginatedResult.Items);
			Assert.Equal(1, paginatedResult.TotalPages);
		}

		// Tests that no tasks are returned if liuid has no tasks
		[Fact]
		public async System.Threading.Tasks.Task LiuIdEmptyStringSingleTask()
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

			ActionResult<Paginated<TaskView>> result = await taskController.GetTaskList(
				userId: Guid.NewGuid() //Random user id
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Empty(paginatedResult.Items);
			Assert.Equal(0, paginatedResult.TotalPages);
		}

		// Tests that only the task connected to a liuid is returned
		[Fact]
		public async System.Threading.Tasks.Task GoodGetSingleTask()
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
				new()
				{
					Activity = "6789",
					Name = "Cooler Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);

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

			var result = await taskController.GetTaskList(userId: user.Id);

			Assert.NotNull(result);

			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Single(paginatedResult.Items);

			Assert.Equal(1, paginatedResult.TotalPages);
		}

		public async System.Threading.Tasks.Task<backend.src.Controllers.TaskController> GetOrderFilterTaskController(
			TrsDbContext db
		)
		{
			var users = new List<User>
			{
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			};

			DateTime date = DateTime.Parse("2025-05-12");

			TrsTask[] newTasks =
			[
				new()
				{
					Activity = "456",
					Name = "A",
					StartDate = date,
					TaskMembers = [],
				},
				new()
				{
					Activity = "123",
					Name = "B",
					StartDate = date.AddDays(-1),
					EndDate = date.AddDays(1),
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddRangeAsync(users);

			newTasks[0]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[0].Id, TaskId = newTasks[0].Id }
				);
			newTasks[0]
				.Favourites.Add(new Favourite() { UserId = users[0].Id, TaskId = newTasks[0].Id });
			newTasks[1]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[0].Id, TaskId = newTasks[1].Id }
				);
			newTasks[1]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[1].Id, TaskId = newTasks[1].Id }
				);

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = users[0].LiuId,
				UserId = users[0].Id,
				Role = Role.User,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);
			return taskController;
		}

		// Tests that filter active works
		[Fact]
		public async System.Threading.Tasks.Task FilterActive()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(filteredBy: TaskFilteredBy.Active);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			var task = Assert.Single(paginatedResult.Items);
			Assert.Equal("A", task.Name);
		}

		// Tests that filter archived works
		[Fact]
		public async System.Threading.Tasks.Task FilterArchived()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(filteredBy: TaskFilteredBy.Archived);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			var task = Assert.Single(paginatedResult.Items);
			Assert.Equal("B", task.Name);
		}

		// Tests that filter archived works
		[Fact]
		public async System.Threading.Tasks.Task OrderNameAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.NameAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		// Tests that order name descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderNameDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.NameDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("B", paginatedResult.Items[0].Name);
			Assert.Equal("A", paginatedResult.Items[1].Name);
		}

		// Tests that order activity ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderActivityAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.ActivityAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("123", paginatedResult.Items[0].Activity);
			Assert.Equal("456", paginatedResult.Items[1].Activity);
		}

		// Tests that order activity descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderActivityDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.ActivityDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("456", paginatedResult.Items[0].Activity);
			Assert.Equal("123", paginatedResult.Items[1].Activity);
		}

		// Tests that order start date ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStartDateAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.StartDateAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-11", paginatedResult.Items[0].StartDate);
			Assert.Equal("2025-05-12", paginatedResult.Items[1].StartDate);
		}

		// Tests that order start date descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStartDateDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.StartDateDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-12", paginatedResult.Items[0].StartDate);
			Assert.Equal("2025-05-11", paginatedResult.Items[1].StartDate);
		}

		// Tests that order end date ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderEndDateAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.EndDateAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("", paginatedResult.Items[0].EndDate);
			Assert.Equal("2025-05-13", paginatedResult.Items[1].EndDate);
		}

		// Tests that order end date descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderEndDateDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.EndDateDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-13", paginatedResult.Items[0].EndDate);
			Assert.Equal("", paginatedResult.Items[1].EndDate);
		}

		// Tests that order status ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStatusAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.StatusAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("", paginatedResult.Items[0].EndDate);
			Assert.Equal("2025-05-13", paginatedResult.Items[1].EndDate);
		}

		// Tests that status descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStatusDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.StatusDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-13", paginatedResult.Items[0].EndDate);
			Assert.Equal("", paginatedResult.Items[1].EndDate);
		}

		//Tests that order favourite Ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderFavouriteAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);

			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.FavouriteAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		//Tests that order favourite Descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderFavouriteDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);

			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.FavouriteDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[1].Name);
			Assert.Equal("B", paginatedResult.Items[0].Name);
		}

		// Tests that order user count ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderUserAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.UsersAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		// Tests that user count descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderUserDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.UsersDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("B", paginatedResult.Items[0].Name);
			Assert.Equal("A", paginatedResult.Items[1].Name);
		}

		// Tests that order not in enum returns bad request
		[Fact]
		public async System.Threading.Tasks.Task OrderDefault()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetTaskList(sortedBy: TaskSortedBy.UsersDesc + 1);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result.Result);
		}
	}

	public class GetAdminTasksTests
	{
		public async System.Threading.Tasks.Task<backend.src.Controllers.TaskController> GetOrderFilterTaskController(
			TrsDbContext db
		)
		{
			var users = new List<User>
			{
				new() { LiuId = "tester", AccountId = "tester" },
				new() { LiuId = "tester2", AccountId = "tester2" },
			};

			DateTime date = DateTime.Parse("2025-05-12");

			TrsTask[] newTasks =
			[
				new()
				{
					Activity = "456",
					Name = "A",
					StartDate = date,
					TaskMembers = [],
				},
				new()
				{
					Activity = "123",
					Name = "B",
					StartDate = date.AddDays(-1),
					EndDate = date.AddDays(1),
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddRangeAsync(users);

			newTasks[0]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[0].Id, TaskId = newTasks[0].Id }
				);
			newTasks[0]
				.Favourites.Add(new Favourite() { UserId = users[0].Id, TaskId = newTasks[0].Id });
			newTasks[1]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[0].Id, TaskId = newTasks[1].Id }
				);
			newTasks[1]
				.TaskMembers.Add(
					new TaskMember() { UserId = users[1].Id, TaskId = newTasks[1].Id }
				);

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = users[0].LiuId,
				UserId = users[0].Id,
				Role = Role.User,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);
			return taskController;
		}

		// Tests that no tasks are returned if liuid has no tasks
		[Fact]
		public async System.Threading.Tasks.Task LiuIdEmptyStringSingleTask()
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

			ActionResult<Paginated<TaskView>> result = await taskController.GetTaskList(
				userId: Guid.NewGuid() //Random user id
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Empty(paginatedResult.Items);
			Assert.Equal(0, paginatedResult.TotalPages);
		}

		// Tests that filter active works
		[Fact]
		public async System.Threading.Tasks.Task FilterActive()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(filteredBy: TaskFilteredBy.Active);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			var task = Assert.Single(paginatedResult.Items);
			Assert.Equal("A", task.Name);
		}

		// Tests that filter archived works
		[Fact]
		public async System.Threading.Tasks.Task FilterArchived()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(filteredBy: TaskFilteredBy.Archived);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			var task = Assert.Single(paginatedResult.Items);
			Assert.Equal("B", task.Name);
		}

		// Tests that filter archived works
		[Fact]
		public async System.Threading.Tasks.Task OrderNameAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.NameAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		// Tests that order name descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderNameDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.NameDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("B", paginatedResult.Items[0].Name);
			Assert.Equal("A", paginatedResult.Items[1].Name);
		}

		// Tests that order activity ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderActivityAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.ActivityAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("123", paginatedResult.Items[0].Activity);
			Assert.Equal("456", paginatedResult.Items[1].Activity);
		}

		// Tests that order activity descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderActivityDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.ActivityDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("456", paginatedResult.Items[0].Activity);
			Assert.Equal("123", paginatedResult.Items[1].Activity);
		}

		// Tests that order start date ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStartDateAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.StartDateAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-11", paginatedResult.Items[0].StartDate);
			Assert.Equal("2025-05-12", paginatedResult.Items[1].StartDate);
		}

		// Tests that order start date descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStartDateDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(
				sortedBy: TaskSortedBy.StartDateDesc
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-12", paginatedResult.Items[0].StartDate);
			Assert.Equal("2025-05-11", paginatedResult.Items[1].StartDate);
		}

		// Tests that order end date ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderEndDateAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.EndDateAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("", paginatedResult.Items[0].EndDate);
			Assert.Equal("2025-05-13", paginatedResult.Items[1].EndDate);
		}

		// Tests that order end date descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderEndDateDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.EndDateDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-13", paginatedResult.Items[0].EndDate);
			Assert.Equal("", paginatedResult.Items[1].EndDate);
		}

		// Tests that order status ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStatusAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.StatusAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("", paginatedResult.Items[0].EndDate);
			Assert.Equal("2025-05-13", paginatedResult.Items[1].EndDate);
		}

		// Tests that status descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderStatusDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.StatusDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("2025-05-13", paginatedResult.Items[0].EndDate);
			Assert.Equal("", paginatedResult.Items[1].EndDate);
		}

		//Tests that order favourite Ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderFavouriteAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);

			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.FavouriteAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		//Tests that order favourite Descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderFavouriteDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);

			var result = await taskController.GetAdminTaskList(
				sortedBy: TaskSortedBy.FavouriteDesc
			);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[1].Name);
			Assert.Equal("B", paginatedResult.Items[0].Name);
		}

		// Tests that order user count ascending works
		[Fact]
		public async System.Threading.Tasks.Task OrderUserAsc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.UsersAsc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("A", paginatedResult.Items[0].Name);
			Assert.Equal("B", paginatedResult.Items[1].Name);
		}

		// Tests that user count descending works
		[Fact]
		public async System.Threading.Tasks.Task OrderUserDesc()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(sortedBy: TaskSortedBy.UsersDesc);

			Assert.NotNull(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			var paginatedResult = okResult.Value as Paginated<TaskView>;
			Assert.NotNull(paginatedResult);

			Assert.Equal("B", paginatedResult.Items[0].Name);
			Assert.Equal("A", paginatedResult.Items[1].Name);
		}

		// Tests that order not in enum returns bad request
		[Fact]
		public async System.Threading.Tasks.Task OrderAdminDefault()
		{
			using var db = new TrsDb().Context;

			var taskController = await GetOrderFilterTaskController(db);
			var result = await taskController.GetAdminTaskList(
				sortedBy: TaskSortedBy.UsersDesc + 1
			);

			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result.Result);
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

			var result = await taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, UserId = user.Id }
			);

			Assert.IsType<OkResult>(result);

			// TODO: Actulally assert result!
		}

		[Fact]
		public async System.Threading.Tasks.Task InvalidTaskId()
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

			var result = await taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = Guid.NewGuid(), UserId = user.Id }
			);
			Assert.NotNull(result);
			var badRequest = result.Result as BadRequestObjectResult;
			Assert.NotNull(badRequest);
			Assert.Equal("Task not found.", badRequest.Value);
			Assert.IsType<BadRequestObjectResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task InvalidLiuId()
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

			var result = await taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, UserId = Guid.NewGuid() }
			);
			Assert.NotNull(result);
			var badRequest = result.Result as BadRequestObjectResult;
			Assert.NotNull(badRequest);
			Assert.IsType<BadRequestObjectResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task EmptyGuidTest()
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

			var result = await taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = Guid.Empty, UserId = user.Id }
			);
			Assert.NotNull(result);
			var badRequest = result.Result as BadRequestObjectResult;
			Assert.NotNull(badRequest);
			Assert.IsType<BadRequestObjectResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task AllreadyMemberTest()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();

			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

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

			newTasks[0]
				.TaskMembers.Add(new TaskMember() { UserId = userId, TaskId = newTasks[0].Id });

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

			var result = await taskController.AddTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, UserId = user.Id }
			);
			Assert.NotNull(result);
			var badRequest = result.Result as BadRequestObjectResult;
			Assert.NotNull(badRequest);
			Assert.Equal("User is already a member.", badRequest.Value);
		}
	}

	public class RemoveTaskMemberTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodRemoveTest()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();

			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskid = Guid.NewGuid();

			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskid,
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddAsync(newTasks[0]);
			await db.Users.AddAsync(user);
			await db.TaskMembers.AddAsync(new TaskMember() { UserId = userId, TaskId = taskid });
			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);
			var taskmember = new TaskMemberCreation() { LiuId = user.LiuId, TaskId = taskid };

			var result = await taskController.RemoveTaskMemebers(taskmember);

			var userRemaining = db
				.TaskMembers.Where(x => x.TaskId == taskid && x.UserId == user.Id)
				.ToList();

			Assert.NotNull(result);
			Assert.Empty(userRemaining);

			Assert.IsType<OkResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task InvalidTaskId()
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

			var result = await taskController.RemoveTaskMemebers(
				new TaskMemberCreation() { TaskId = Guid.NewGuid(), LiuId = user.LiuId }
			);
			Assert.NotNull(result);

			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task InvalidLiuId()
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

			var result = await taskController.RemoveTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, LiuId = "bad liuid" }
			);
			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task EmptyGuidTest()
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

			var result = await taskController.RemoveTaskMemebers(
				new TaskMemberCreation() { TaskId = Guid.Empty, LiuId = user.LiuId }
			);
			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task NoTaskMembersTest()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();

			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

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

			var result = await taskController.RemoveTaskMemebers(
				new TaskMemberCreation() { TaskId = newTasks[0].Id, LiuId = user.LiuId }
			);
			Assert.NotNull(result);
			Assert.IsType<BadRequestResult>(result);
		}
	}

	public class AddTaskMonthTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodAddTaskMonth()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskid = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskid,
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

			var result = await taskController.AddTaskMonth(
				new TaskMonthRequest()
				{
					TaskId = taskid,
					Month = 1,
					Year = 2025,
				}
			);

			Assert.IsType<OkResult>(result);
			var tmm = db.TaskMonthMappings.ToList();
			Assert.Single(tmm);
		}
	}

	public class DeleteTaskMonthTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodDeleteTaskMonth()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();

			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);

			await db.TaskMonthMappings.AddAsync(
				new TaskMonthMapping()
				{
					TaskId = taskId,
					UserId = userId,
					Year = 2025,
					Month = 1,
				}
			);

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			var result = await taskController.DeleteTaskMonth(
				new TaskMonthRequest()
				{
					TaskId = taskId,
					Month = 1,
					Year = 2025,
				}
			);

			Assert.IsType<OkResult>(result);

			var tmm = db.TaskMonthMappings.ToList();
			Assert.Empty(tmm);
		}
	}

	public class TaskUserSearchTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodTaskUserSearch()
		{
			using var db = new TrsDb().Context;

			User user = new() { LiuId = "tester", AccountId = "tester" };

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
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

			var result = await taskController.TaskUserSearch(
				taskId: taskId,
				count: 10,
				search: "test"
			);

			Assert.IsType<ActionResult<List<UserView>>>(result);
			var okResult = result.Result as OkObjectResult;
			Assert.NotNull(okResult);
			Assert.IsType<List<UserView>>(okResult.Value);
			var res = okResult.Value as List<UserView>;
			Assert.NotNull(res);
			Assert.Equal(user.LiuId, res[0].LiuId);
		}
	}

	public class GetMembersOfTaskTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodGetMembersOfTasks()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);
			await db.TaskMembers.AddAsync(new TaskMember() { TaskId = taskId, UserId = user.Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			var result = await taskController.GetMembersOfTasks(taskIds: taskId.ToString());

			Assert.IsType<OkObjectResult>(result);
			var okResult = result as OkObjectResult;
			Assert.NotNull(okResult);
			var res = okResult.Value as List<UserView>;
			Assert.NotNull(res);
			Assert.Equal(user.LiuId, res[0].LiuId);
		}

		[Fact]
		public async System.Threading.Tasks.Task GetMembersOfTasksBadList()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);
			await db.TaskMembers.AddAsync(new TaskMember() { TaskId = taskId, UserId = user.Id });

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			var result = await taskController.GetMembersOfTasks(
				taskIds: "123981827386.1245341.1414=verybadlist"
			);

			Assert.IsType<BadRequestResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task GetMembersOfTasksNoMembers()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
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

			var result = await taskController.GetMembersOfTasks(taskIds: taskId.ToString());

			Assert.IsType<BadRequestResult>(result);
		}
	}

	public class CopyTaskMonthsTests
	{
		[Fact]
		public async System.Threading.Tasks.Task GoodCopyTaskMonths()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
					Activity = "12345",
					Name = "Cool Task",
					StartDate = DateTime.Now,
					TaskMembers = [],
				},
			];

			await db.Tasks.AddRangeAsync(newTasks);
			await db.Users.AddAsync(user);

			await db.TaskMonthMappings.AddAsync(
				new TaskMonthMapping()
				{
					TaskId = taskId,
					UserId = userId,
					Year = 2024,
					Month = 1,
				}
			);

			await db.SaveChangesAsync();

			var sessionContext = new SessionContext()
			{
				LiuId = user.LiuId,
				UserId = user.Id,
				Role = Role.Admin,
			};

			var taskController = new backend.src.Controllers.TaskController(db, sessionContext);

			var result = await taskController.CopyTaskMonths(
				new CopyMonthRequest() { Month = 1, Year = 2025 }
			);

			Assert.IsType<OkResult>(result);
		}

		[Fact]
		public async System.Threading.Tasks.Task BadCopyTaskMonth()
		{
			using var db = new TrsDb().Context;

			Guid userId = Guid.NewGuid();
			User user = new()
			{
				Id = userId,
				LiuId = "tester",
				AccountId = "tester",
			};

			Guid taskId = Guid.NewGuid();
			TrsTask[] newTasks =
			[
				new()
				{
					Id = taskId,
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

			var result = await taskController.CopyTaskMonths(
				new CopyMonthRequest() { Month = 1, Year = 2025 }
			);

			Assert.IsType<NotFoundObjectResult>(result);
		}
	}
}
