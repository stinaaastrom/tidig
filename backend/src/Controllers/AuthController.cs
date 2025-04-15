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

			if (userId == null)
			{
				var newUser = new User { LiuId = liuid };
				db.User.Add(newUser);
				db.SaveChanges();
				userId = newUser.Id;
			}

			HttpContext.Session.SetString("userId", userId);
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

			if (liuid == "")
			{
				return Unauthorized();
			}

			var sessionData = new SessionData { LiuId = liuid, Role = role };
			return Ok(sessionData);
		}
	}
}
