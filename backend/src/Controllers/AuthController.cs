using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	[ApiController]
	public class AuthController(TrsDbContext db) : ControllerBase
	{
		[HttpGet("login")]
		public ActionResult Login([FromQuery] string liuid)
		{
			if (liuid == null)
				return BadRequest();

			HttpContext.Session.SetString("userId", liuid);

			Console.WriteLine(HttpContext.Session.Id);
			// TODO: Get role from liu api
			// var role = "user

			return Ok();
		}

		[HttpGet("role/{token}")]
		public ActionResult<string?> GetSession(string token)
		{
			HttpContext.Session.SetString("apinyckel", "test");

			// TODO: Get role from liu api
			var role = "user";

			return Ok(role);
		}

		[HttpPost("session")]
		public ActionResult<Task> SetSession()
		{
			HttpContext.Session.SetString("session", "very random");
			return Ok();
		}

		// [HttpGet("login")]
		// public ActionResult<string> Login()
		// {
		// 	Console.WriteLine("Login");
		// 	return Ok("log in!\n");
		// }
	}

	class SessionData()
	{
		public required string token { get; set; }
	}
}
