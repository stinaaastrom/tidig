using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Microsoft.EntityFrameworkCore.Migrations.Operations;
	using Models;

	[ApiController]
	public class DebugController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("reset")]
		public ActionResult Reset()
		{
			db.Database.EnsureDeleted();
			db.Database.EnsureCreated();
			db.Database.Migrate();

			return Ok("Database reset successfully");
		}

		[HttpGet("seed")]
		public ActionResult Seed()
		{
			Console.WriteLine("Seeding database...");
			// Clear existing data
			db.User.ExecuteDelete();
			db.Task.ExecuteDelete();
			var tableExists = db.Database.ExecuteSqlRaw(
				"SELECT name FROM sqlite_master WHERE type='table' AND name='sqlite_sequence'"
			);

			if (tableExists > 0)
			{
				db.Database.ExecuteSqlRaw("DELETE FROM sqlite_sequence");
			}

			// Users
			List<User> users = new List<User>
			{
				new User { LiuId = "fakeuser" },
				new User { LiuId = "jakob" },
				new User { LiuId = "axebe" },
				new User { LiuId = "alial" },
				new User { LiuId = "samak" },
				new User { LiuId = "janedoe" },
				new User { LiuId = "johnsmith" },
			};

			// Force a fake id for fakeuser to make it easier to test
			users[0].Id = Guid.Parse("00000000-0000-0000-0000-000000000001");

			// UserIDs
			List<Guid> userIds = new List<Guid>
			{
				users[0].Id,
				users[1].Id,
				users[2].Id,
				users[3].Id,
				users[4].Id,
				users[5].Id,
				users[6].Id,
			};

			// Create Taskids.
			List<Guid> taskIds = new List<Guid>
			{
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
				Guid.NewGuid(),
			};

			Console.WriteLine("Added users and task IDs");

			db.User.AddRange(users);

			// Create tasks
			List<Task> tasks = new List<Task>
			{
				new Task
				{
					Id = taskIds[0],
					Name = "Babysitting",
					Activity = "8632",
					StartDate = DateTime.Now,
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[1],
							TaskId = taskIds[0],
							User = users[1],
						},
						new TaskMember
						{
							UserId = userIds[2],
							TaskId = taskIds[0],
							User = users[2],
						},
					},
				},
				new Task
				{
					Id = taskIds[1],
					Name = "Lisam",
					Activity = "9215",
					StartDate = DateTime.Now,
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[0],
							TaskId = taskIds[1],
							User = users[0],
						},
						new TaskMember
						{
							UserId = userIds[5],
							TaskId = taskIds[1],
							User = users[5],
						},
					},
				},
				new Task
				{
					Id = taskIds[2],
					Name = "Coding",
					Activity = "1242",
					StartDate = DateTime.Now,
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[4],
							TaskId = taskIds[2],
							User = users[4],
						},
						new TaskMember
						{
							UserId = userIds[3],
							TaskId = taskIds[2],
							User = users[3],
						},
					},
				},
				new Task
				{
					Id = taskIds[3],
					Name = "Task1",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-04-20"),
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[2],
							TaskId = taskIds[3],
							User = users[2],
						},
						new TaskMember
						{
							UserId = userIds[1],
							TaskId = taskIds[3],
							User = users[1],
						},
					},
					Favourites = new List<Favourite>
					{
						new Favourite
						{
							UserId = userIds[2],
							TaskId = taskIds[3],
							User = users[2],
						},
						new Favourite
						{
							UserId = userIds[1],
							TaskId = taskIds[3],
							User = users[1],
						},
					},
				},
				new Task
				{
					Id = taskIds[4],
					Name = "Task2",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-05-10"),
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[0],
							TaskId = taskIds[4],
							User = users[0],
						},
						new TaskMember
						{
							UserId = userIds[2],
							TaskId = taskIds[4],
							User = users[2],
						},
					},
					Favourites = new List<Favourite>
					{
						new Favourite
						{
							UserId = userIds[0],
							TaskId = taskIds[4],
							User = users[0],
						},
					},
				},
				new Task
				{
					Id = taskIds[5],
					Name = "Project Kickoff",
					Activity = "14091023",
					StartDate = DateTime.Now.AddDays(-10).AddYears(-1),
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[3],
							TaskId = taskIds[5],
							User = users[3],
						},
						new TaskMember
						{
							UserId = userIds[5],
							TaskId = taskIds[5],
							User = users[5],
						},
						new TaskMember
						{
							UserId = userIds[0],
							TaskId = taskIds[5],
							User = users[0],
						},
					},
					Favourites = new List<Favourite>
					{
						new Favourite
						{
							UserId = userIds[3],
							TaskId = taskIds[5],
							User = users[3],
						},
					},
				},
				new Task
				{
					Id = taskIds[6],
					Name = "Design Review",
					Activity = "68901312",
					StartDate = DateTime.Now.AddDays(-5).AddMonths(4).AddYears(-2),
					TaskMembers = new List<TaskMember>
					{
						new TaskMember
						{
							UserId = userIds[2],
							TaskId = taskIds[6],
							User = users[2],
						},
						new TaskMember
						{
							UserId = userIds[3],
							TaskId = taskIds[6],
							User = users[3],
						},
					},
				},
			};

			db.Task.AddRange(tasks);
			Console.WriteLine("Added tasks");

			// Create reported times
			List<Time> reportedTimes = new List<Time>
			{
				new Time
				{
					Date = DateTime.Today.AddDays(-1),
					Minutes = 120,
					TaskId = taskIds[0], // Set foreign key
					UserId = userIds[0], // Set foreign key
					User = users[0], // Set foreign key
					Task = tasks[0], // Set foreign key
				},
				new Time
                {
                    Date = DateTime.Today.AddDays(-1).AddMonths(-2),
                    Minutes = 9600,
                    TaskId = taskIds[4], // Set foreign key
                    UserId = userIds[0], // Set foreign key
                    User = users[0], // Set foreign key
                    Task = tasks[4], // Set foreign key
                },
                new Time
                {
                    Date = DateTime.Today.AddDays(-6),
                    Minutes = 400,
                    TaskId = taskIds[4], // Set foreign key
                    UserId = userIds[0], // Set foreign key
                    User = users[0], // Set foreign key
                    Task = tasks[4], // Set foreign key
                },
                new Time
                {
                    Date = DateTime.Today.AddDays(-1).AddMonths(-3),
                    Minutes = 9122,
                    TaskId = taskIds[5], // Set foreign key
                    UserId = userIds[0], // Set foreign key
                    User = users[0], // Set foreign key
                    Task = tasks[5], // Set foreign key
                },
                new Time
                {
                    Date = DateTime.Today.AddDays(-1).AddMonths(3).AddYears(-1),
                    Minutes = 531,
                    TaskId = taskIds[5], // Set foreign key
                    UserId = userIds[0], // Set foreign key
                    User = users[0], // Set foreign key
                    Task = tasks[5], // Set foreign key
                },
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-2),
					Minutes = 9600,
					TaskId = taskIds[4], // Set foreign key
					UserId = userIds[0], // Set foreign key
					User = users[0], // Set foreign key
					Task = tasks[4], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-6),
					Minutes = 400,
					TaskId = taskIds[4], // Set foreign key
					UserId = userIds[0], // Set foreign key
					User = users[0], // Set foreign key
					Task = tasks[4], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-3),
					Minutes = 9122,
					TaskId = taskIds[5], // Set foreign key
					UserId = userIds[0], // Set foreign key
					User = users[0], // Set foreign key
					Task = tasks[5], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(3).AddYears(-1),
					Minutes = 531,
					TaskId = taskIds[5], // Set foreign key
					UserId = userIds[0], // Set foreign key
					User = users[0], // Set foreign key
					Task = tasks[5], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-2),
					Minutes = 90,
					TaskId = taskIds[2], // Set foreign key
					UserId = userIds[1], // Set foreign key
					User = users[1], // Set foreign key
					Task = tasks[2], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-3),
					Minutes = 150,
					TaskId = taskIds[5], // Set foreign key
					UserId = userIds[2], // Set foreign key
					User = users[2], // Set foreign key
					Task = tasks[5], // Set foreign key
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-4),
					Minutes = 200,
					TaskId = taskIds[1], // Set foreign key
					UserId = userIds[1], // Set foreign key
					User = users[1], // Set foreign key
					Task = tasks[1], // Set foreign key
				},
			};

			db.Time.AddRange(reportedTimes);
			Console.WriteLine("added reported times");

			db.SaveChanges();
			Console.WriteLine("Saved changes to database");

			return Ok("Seed data inserted successfully");
		}
	}
}
