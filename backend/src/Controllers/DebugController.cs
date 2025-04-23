using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class DebugController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("seed")]
		public ActionResult Seed()
		{
			// Clear existing data
			db.User.ExecuteDelete();
			db.Task.ExecuteDelete();
			db.Database.ExecuteSqlRaw("DELETE from sqlite_sequence");

			// Create users
			List<User> users = new List<User>
			{
				new User { LiuId = "jakob", AccountId = "jakob" },
				new User { LiuId = "axebe", AccountId = "axebe" },
				new User { LiuId = "alial", AccountId = "alial" },
				new User { LiuId = "samak", AccountId = "samak" },
				new User { LiuId = "janedoe", AccountId = "janedoe" },
				new User { LiuId = "johnsmith", AccountId = "johnsmith" },
			};

			db.User.AddRange(users);

			// Create tasks
			List<Task> tasks = new List<Task>
			{
				new Task
				{
					Name = "Babysitting",
					Activity = "8632",
					StartDate = DateTime.Now,
					Users = new List<User> { users[0], users[1] },
				},
				new Task
				{
					Name = "Lisam",
					Activity = "9215",
					StartDate = DateTime.Now,
					Users = new List<User> { users[2] },
				},
				new Task
				{
					Name = "Coding",
					Activity = "1242",
					StartDate = DateTime.Now,
					Users = new List<User> { users[1], users[2] },
				},
				new Task
				{
					Name = "Task1",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-04-20"),
					Users = new List<User> { users[2] },
				},
				new Task
				{
					Name = "Task2",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-05-10"),
					Users = new List<User> { users[1] },
				},
				new Task
				{
					Name = "Project Kickoff",
					Activity = "14091023",
					StartDate = DateTime.Now.AddDays(-10),
					Users = new List<User> { users[3], users[4] },
				},
				new Task
				{
					Name = "Design Review",
					Activity = "68901312",
					StartDate = DateTime.Now.AddDays(-5),
					Users = new List<User> { users[5] },
				},
			};

			db.Task.AddRange(tasks);

			// Create reported times
			List<Time> reportedTimes = new List<Time>
			{
				new Time
				{
					Date = DateTime.Now.AddDays(-1),
					Minutes = 120,
					TaskId = tasks[0].Id, // Set foreign key
					UserId = users[0].Id, // Set foreign key
				},
				new Time
				{
					Date = DateTime.Now.AddDays(-2),
					Minutes = 90,
					TaskId = tasks[1].Id, // Set foreign key
					UserId = users[2].Id, // Set foreign key
				},
				new Time
				{
					Date = DateTime.Now.AddDays(-3),
					Minutes = 150,
					TaskId = tasks[2].Id, // Set foreign key
					UserId = users[1].Id, // Set foreign key
				},
				new Time
				{
					Date = DateTime.Now.AddDays(-4),
					Minutes = 200,
					TaskId = tasks[3].Id, // Set foreign key
					UserId = users[2].Id, // Set foreign key
				},
			};

			db.Time.AddRange(reportedTimes);

			db.SaveChanges();

			return Ok("Seed data inserted successfully");
		}
	}
}
