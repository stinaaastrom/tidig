using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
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

			User bob = new() { LiuId = "bob", AccountId = "bob" };
			User alice = new() { LiuId = "alice", AccountId = "alice" };

			await db.AddRangeAsync([bob, alice]);

			Guid[] taskIds = [Guid.NewGuid(), Guid.NewGuid()];

			await db.Task.AddAsync(
				new()
				{
					Id = taskIds[0],
					Name = "Skicka ut fakturor",
					Activity = "8632",
					StartDate = DateTime.Parse("2025-03-01"),
					TaskMembers = [new() { UserId = bob.Id, TaskId = taskIds[0] }],
				}
			);

			await db.Time.AddAsync(
				new()
				{
					Date = DateTime.Parse("2025-04-10"),
					Minutes = 4 * 60,
					TaskId = taskIds[0],
					UserId = bob.Id,
				}
			);

			await db.TaskMonthMappings.AddAsync(
				new()
				{
					TaskId = taskIds[0],
					UserId = bob.Id,
					Month = 4,
					Year = 2025,
				}
			);

			await db.SaveChangesAsync();

			return Ok("Seed data inserted successfully");
		}
	}
}
