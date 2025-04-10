using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	public class LoginData { }

	public class SessionData
	{
		public required string LiuId { get; set; }
		public required string Role { get; set; }
	}

	[ApiController]
	public class AuthController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpGet("login")]
		public async Task<ActionResult<Guid>> Login(
			[FromQuery] string liuid,
			[FromQuery] Role role = Role.User
		)
		{
			if (liuid == null)
				return BadRequest();

			var session = await db.Session.AddAsync(new Session { UserId = 1, Role = role });
			await db.SaveChangesAsync();

			var userId = await db
				.User.Where(user => user.LiuId == liuid)
				.Select(user => user.Id)
				.FirstOrDefaultAsync();

			if (userId == 0)
			{
				var newUser = new User { LiuId = liuid };
				await db.User.AddAsync(newUser);
				await db.SaveChangesAsync();
				userId = newUser.Id;
			}

			return Ok(session.Entity.Id);
		}

		[HttpGet("session")]
		public ActionResult<SessionData> GetSession()
		{
			return Ok(new SessionData { LiuId = session.LiuId, Role = "user" });
		}
	}
}
