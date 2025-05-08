using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.Data.Common;
	using Microsoft.EntityFrameworkCore.Migrations.Operations;
	using Models;

	[ApiController]
	public class DebugController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("reset")]
		public async Task<ActionResult> Reset()
		{
			await db.Database.EnsureDeletedAsync();
			await db.Database.EnsureCreatedAsync();
			return Ok("Database reset successfully");
		}

		[HttpGet("seed")]
		public async Task<ActionResult> Seed()
		{
			await Reset();
			Console.WriteLine("Seeding database!");

			List<User> users =
			[
				new User { LiuId = "jakob", AccountId = "jakob" },
				new User { LiuId = "axebe", AccountId = "axebe" },
				new User { LiuId = "alial", AccountId = "alial" },
				new User { LiuId = "samak", AccountId = "samak" },
				new User { LiuId = "janedoe", AccountId = "janedoe" },
				new User { LiuId = "johnsmith", AccountId = "johnsmith" },
				new User { LiuId = "bob", AccountId = "bob" },
			];
			await db.User.AddRangeAsync(users);

			var taskIds = Enumerable.Range(1, 50).Select(_ => Guid.NewGuid()).ToList();
			List<Task> tasks =
			[
				new Task
				{
					Id = taskIds[0],
					Name = "Babysitting",
					Activity = "8632",
					StartDate = DateTime.Parse("2025-04-20"),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "axebe").Id,
							TaskId = taskIds[0],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[0],
						},
					],
				},
				new Task
				{
					Id = taskIds[1],
					Name = "Lisam",
					Activity = "9215",
					StartDate = DateTime.Now,
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[1],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[1],
						},
					],
				},
				new Task
				{
					Id = taskIds[2],
					Name = "Coding",
					Activity = "1242",
					StartDate = DateTime.Now,
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[2],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[2],
						},
					],
				},
				new Task
				{
					Id = taskIds[3],
					Name = "Task1",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-04-20"),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[3],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "axebe").Id,
							TaskId = taskIds[3],
						},
					],
					Favourites =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[3],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "axebe").Id,
							TaskId = taskIds[3],
						},
					],
				},
				new Task
				{
					Id = taskIds[4],
					Name = "April Fools KICKOFF",
					Activity = "1242",
					StartDate = DateTime.Now,
					EndDate = DateTime.Parse("2025-04-01"),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[4],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[4],
						},
					],
					Favourites =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[4],
						},
					],
				},
				new Task
				{
					Id = taskIds[5],
					Name = "Project Kickoff",
					Activity = "14091023",
					StartDate = DateTime.Now.AddDays(-10).AddYears(-1),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[5],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[5],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[5],
						},
					],
					Favourites =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[5],
						},
					],
				},
				new Task
				{
					Id = taskIds[6],
					Name = "Design Review",
					Activity = "68901312",
					StartDate = DateTime.Now.AddDays(-5).AddMonths(4).AddYears(-2),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[6],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[6],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[6],
						},
					],
				},
				// Additional tasks
				new Task
				{
					Id = taskIds[7],
					Name = "Weekly Meeting",
					Activity = "1001",
					StartDate = DateTime.Now.AddDays(-1),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[8],
					Name = "Client Presentation",
					Activity = "1002",
					StartDate = DateTime.Now.AddDays(1),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[8],
						},
					],
				},
				new Task
				{
					Id = taskIds[9],
					Name = "Code Review",
					Activity = "1003",
					StartDate = DateTime.Now.AddDays(2),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[9],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[9],
						},
					],
				},
				new Task
				{
					Id = taskIds[10],
					Name = "Sprint Planning",
					Activity = "1004",
					StartDate = DateTime.Now.AddDays(3),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[11],
					Name = "Feature Development",
					Activity = "1005",
					StartDate = DateTime.Now.AddDays(4),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[11],
						},
					],
				},
				new Task
				{
					Id = taskIds[12],
					Name = "Testing",
					Activity = "1006",
					StartDate = DateTime.Now.AddDays(5),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[12],
						},
					],
				},
				new Task
				{
					Id = taskIds[13],
					Name = "Deployment",
					Activity = "1007",
					StartDate = DateTime.Now.AddDays(6),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[13],
						},
					],
				},
				new Task
				{
					Id = taskIds[14],
					Name = "Documentation",
					Activity = "1008",
					StartDate = DateTime.Now.AddDays(7),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[15],
					Name = "Feedback Session",
					Activity = "1009",
					StartDate = DateTime.Now.AddDays(8),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[15],
						},
					],
				},
				new Task
				{
					Id = taskIds[16],
					Name = "Retrospective",
					Activity = "1010",
					StartDate = DateTime.Now.AddDays(9),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[17],
					Name = "Team Building",
					Activity = "1011",
					StartDate = DateTime.Now.AddDays(10),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[17],
						},
					],
				},
				new Task
				{
					Id = taskIds[18],
					Name = "Market Research",
					Activity = "1012",
					StartDate = DateTime.Now.AddDays(11),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[19],
					Name = "Product Launch",
					Activity = "1013",
					StartDate = DateTime.Now.AddDays(12),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[19],
						},
					],
				},
				new Task
				{
					Id = taskIds[20],
					Name = "Sales Strategy",
					Activity = "1014",
					StartDate = DateTime.Now.AddDays(13),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[21],
					Name = "Client Follow-up",
					Activity = "1015",
					StartDate = DateTime.Now.AddDays(14),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[21],
						},
					],
				},
				new Task
				{
					Id = taskIds[22],
					Name = "Budget Review",
					Activity = "1016",
					StartDate = DateTime.Now.AddDays(15),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[23],
					Name = "Risk Assessment",
					Activity = "1017",
					StartDate = DateTime.Now.AddDays(16),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[23],
						},
					],
				},
				new Task
				{
					Id = taskIds[24],
					Name = "Compliance Check",
					Activity = "1018",
					StartDate = DateTime.Now.AddDays(17),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[25],
					Name = "Training Session",
					Activity = "1019",
					StartDate = DateTime.Now.AddDays(18),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[25],
						},
					],
				},
				new Task
				{
					Id = taskIds[26],
					Name = "Networking Event",
					Activity = "1020",
					StartDate = DateTime.Now.AddDays(19),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[27],
					Name = "Product Review",
					Activity = "1021",
					StartDate = DateTime.Now.AddDays(20),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[27],
						},
					],
				},
				new Task
				{
					Id = taskIds[28],
					Name = "Customer Feedback",
					Activity = "1022",
					StartDate = DateTime.Now.AddDays(21),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[28],
						},
					],
				},
				new Task
				{
					Id = taskIds[29],
					Name = "Market Analysis",
					Activity = "1023",
					StartDate = DateTime.Now.AddDays(22),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[30],
					Name = "Sales Forecasting",
					Activity = "1024",
					StartDate = DateTime.Now.AddDays(23),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[30],
						},
					],
				},
				new Task
				{
					Id = taskIds[31],
					Name = "Product Development",
					Activity = "1025",
					StartDate = DateTime.Now.AddDays(24),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[31],
						},
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[31],
						},
					],
				},
				new Task
				{
					Id = taskIds[32],
					Name = "User Testing",
					Activity = "1026",
					StartDate = DateTime.Now.AddDays(25),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[33],
					Name = "Launch Planning",
					Activity = "1027",
					StartDate = DateTime.Now.AddDays(26),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[33],
						},
					],
				},
				new Task
				{
					Id = taskIds[34],
					Name = "Social Media Strategy",
					Activity = "1028",
					StartDate = DateTime.Now.AddDays(27),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[34],
						},
					],
				},
				new Task
				{
					Id = taskIds[35],
					Name = "Content Creation",
					Activity = "1029",
					StartDate = DateTime.Now.AddDays(28),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[35],
						},
					],
				},
				new Task
				{
					Id = taskIds[36],
					Name = "SEO Optimization",
					Activity = "1030",
					StartDate = DateTime.Now.AddDays(29),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[37],
					Name = "Email Campaign",
					Activity = "1031",
					StartDate = DateTime.Now.AddDays(30),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[37],
						},
					],
				},
				new Task
				{
					Id = taskIds[38],
					Name = "Webinar Preparation",
					Activity = "1032",
					StartDate = DateTime.Now.AddDays(31),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[39],
					Name = "Client Onboarding",
					Activity = "1033",
					StartDate = DateTime.Now.AddDays(32),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "johnsmith").Id,
							TaskId = taskIds[39],
						},
					],
				},
				new Task
				{
					Id = taskIds[40],
					Name = "Annual Review",
					Activity = "1034",
					StartDate = DateTime.Now.AddDays(33),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[41],
					Name = "Team Evaluation",
					Activity = "1035",
					StartDate = DateTime.Now.AddDays(34),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "alial").Id,
							TaskId = taskIds[41],
						},
					],
				},
				new Task
				{
					Id = taskIds[42],
					Name = "Performance Metrics",
					Activity = "1036",
					StartDate = DateTime.Now.AddDays(35),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[43],
					Name = "Strategic Planning",
					Activity = "1037",
					StartDate = DateTime.Now.AddDays(36),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "jakob").Id,
							TaskId = taskIds[43],
						},
					],
				},
				new Task
				{
					Id = taskIds[44],
					Name = "Risk Management",
					Activity = "1038",
					StartDate = DateTime.Now.AddDays(37),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[45],
					Name = "Crisis Management",
					Activity = "1039",
					StartDate = DateTime.Now.AddDays(38),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "samak").Id,
							TaskId = taskIds[45],
						},
					],
				},
				new Task
				{
					Id = taskIds[46],
					Name = "Innovation Workshop",
					Activity = "1040",
					StartDate = DateTime.Now.AddDays(39),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[47],
					Name = "Networking Dinner",
					Activity = "1041",
					StartDate = DateTime.Now.AddDays(40),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "bob").Id,
							TaskId = taskIds[47],
						},
					],
				},
				new Task
				{
					Id = taskIds[48],
					Name = "Final Review",
					Activity = "1042",
					StartDate = DateTime.Now.AddDays(41),
					TaskMembers = [],
				},
				new Task
				{
					Id = taskIds[49],
					Name = "Project Closure",
					Activity = "1043",
					StartDate = DateTime.Now.AddDays(42),
					TaskMembers =
					[
						new()
						{
							UserId = users.First(u => u.LiuId == "janedoe").Id,
							TaskId = taskIds[49],
						},
					],
				},
			];

			await db.Task.AddRangeAsync(tasks);

			List<Time> times =
			[
				new Time
				{
					Date = DateTime.Today.AddDays(-1),
					Minutes = 120,
					TaskId = tasks.First(t => t.Name == "Babysitting").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-2),
					Minutes = 9600,
					TaskId = tasks.First(t => t.Name == "Babysitting").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-6),
					Minutes = 400,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-3),
					Minutes = 9122,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(3).AddYears(-1),
					Minutes = 531,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-2),
					Minutes = 9600,
					TaskId = tasks.First(t => t.Name == "Babysitting").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-6),
					Minutes = 400,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(-3),
					Minutes = 9122,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-1).AddMonths(3).AddYears(-1),
					Minutes = 531,
					TaskId = tasks.First(t => t.Name == "Task1").Id,
					UserId = users.First(u => u.LiuId == "jakob").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-2),
					Minutes = 90,
					TaskId = tasks.First(t => t.Name == "Code Review").Id,
					UserId = users.First(u => u.LiuId == "axebe").Id,
				},
				new Time
				{
					Date = DateTime.Parse("2025-04-02"),
					Minutes = 600,
					TaskId = tasks.First(t => t.Name == "April Fools KICKOFF").Id,
					UserId = users.First(u => u.LiuId == "alial").Id,
				},
				new Time
				{
					Date = DateTime.Parse("2025-04-01"),
					Minutes = 150,
					TaskId = tasks.First(t => t.Name == "April Fools KICKOFF").Id,
					UserId = users.First(u => u.LiuId == "alial").Id,
				},
				new Time
				{
					Date = DateTime.Today.AddDays(-4),
					Minutes = 200,
					TaskId = tasks.First(t => t.Name == "Project Kickoff").Id,
					UserId = users.First(u => u.LiuId == "samak").Id,
				},
			];
			await db.Time.AddRangeAsync(times);

			var uniqueMappings = new HashSet<(Guid UserId, Guid TaskId, int Year, int Month)>();

			var taskMonthMappings = new List<TaskMonthMapping>();

			foreach (var time in times)
			{
				var key = (time.UserId, time.TaskId, time.Date.Year, time.Date.Month);

				if (!uniqueMappings.Add(key))
					continue; // Skip if already exists

				taskMonthMappings.Add(
					new TaskMonthMapping
					{
						UserId = time.UserId,
						TaskId = time.TaskId,
						Year = time.Date.Year,
						Month = time.Date.Month,
					}
				);
			}

			await db.TaskMonthMappings.AddRangeAsync(taskMonthMappings);

			await db.SaveChangesAsync();
			Console.WriteLine("Seed data inserted successfully");
			return Ok("Seed data inserted successfully");
		}
	}
}
