using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class DebugController(TrsDbContext db) : ControllerBase
	{
		// /login?liuid=axebe390
		[HttpGet("seed")]
		public ActionResult Seed()
		{
			db.User.ExecuteDelete();
			db.Task.ExecuteDelete();
			db.Database.ExecuteSqlRaw("DELETE from sqlite_sequence");

			List<User> users =
			[
				new User { LiuId = "axebe" },
				new User { LiuId = "alial" },
				new User { LiuId = "samak" },
			];

			db.User.AddRange(users);

			db.Task.AddRange(
				[
					new Task
					{
						Name = "Babysitting",
						Activity = "8632",
						StartDate = DateTime.Now,
						Users = [users[0], users[1]],
					},
					new Task
					{
						Name = "Lisam",
						Activity = "9215",
						StartDate = DateTime.Now,
						Users = [users[2]],
					},
					new Task
					{
						Name = "Coding",
						Activity = "1242",
						StartDate = DateTime.Now,
						Users = [users[1], users[2]],
					},
					new Task
					{
						Name = "Task1",
						Activity = "1242",
						StartDate = DateTime.Now,
						EndDate = DateTime.Parse("2025-04-20"),
						Users = [users[2]],
					},
					new Task
					{
						Name = "Task2",
						Activity = "1242",
						StartDate = DateTime.Now,
						EndDate = DateTime.Parse("2025-05-10"),
						Users = [users[1]],
					},
				]
			);

			db.SaveChanges();
			db.Session.Add(new Session { UserId = 1, Role = Role.User });
			db.SaveChanges();

			return Ok();
		}
	}
}
