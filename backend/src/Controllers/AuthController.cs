using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using Microsoft.EntityFrameworkCore;
	using Models;

	public class LoginData
	{
		[Required]
		public required Guid SessionId { get; set; }
	}

	public class SessionData
	{
		[Required]
		public required string LiuId { get; set; }

		[Required]
		public required string Role { get; set; }
	}

	[ApiController]
	public class AuthController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpGet("login")]
		public async Task<ActionResult<LoginData>> Login(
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

			if (userId == null)
			{
				var newUser = new User { LiuId = liuid };
				await db.User.AddAsync(newUser);
				await db.SaveChangesAsync();
				userId = newUser.Id;
			}

			HttpContext.Session.SetString("userId", userId);
			HttpContext.Session.SetString("liuid", liuid);
			HttpContext.Session.SetString("role", role ?? "user");

			return Ok();
		}

		[HttpGet("session")]
		public ActionResult<SessionData> GetSession()
		{
			Console.WriteLine(HttpContext.Session.Id);

			var liuid = HttpContext.Session.GetString("liuid") ?? "";
			var role = HttpContext.Session.GetString("role") ?? "user";

			if (liuid == "")
			{
				return Unauthorized();
			}

			var sessionData = new SessionData { LiuId = liuid, Role = role };
			return Ok(sessionData);
		}
	}
}
