using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	public class SessionData
	{
		public required string LiuId { get; set; }
		public required string Role { get; set; }
	}

	[ApiController]
	public class AuthController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("login")]
		public ActionResult Login([FromQuery] string liuid, [FromQuery] string role)
		{
			if (liuid == null)
				return BadRequest();

			var userId = db
				.User.Where(user => user.LiuId == liuid)
				.Select(user => user.Id)
				.FirstOrDefault();

			if (userId == 0)
			{
				var newUser = new User { LiuId = liuid };
				db.User.Add(newUser);
				db.SaveChanges();
				userId = newUser.Id;
			}

			HttpContext.Session.SetInt32("userId", userId);
			HttpContext.Session.SetString("liuid", liuid);
			HttpContext.Session.SetString("role", role ?? "user");

			return Ok();
		}

		[HttpGet("session")]
		public ActionResult<SessionData> SetSession()
		{
			Console.WriteLine(HttpContext.Session.Id);

			var liuid = HttpContext.Session.GetString("liuid") ?? "";
			var role = HttpContext.Session.GetString("role") ?? "user";

			var sessionData = new SessionData { LiuId = liuid, Role = role };
			return Ok(sessionData);
		}

		// [HttpGet("login")]
		// public ActionResult<string> Login()
		// {
		// 	Console.WriteLine("Login");
		// 	return Ok("log in!\n");
		// }
	}
}
