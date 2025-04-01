using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Models;

	/*
	TODO: first time users log in we neeed to create them!
	*/
	[ApiController]
	public class UserController(TrsDbContext db) : ControllerBase
	{
		[HttpPost("user")]
		public ActionResult CreateUser(string LiU_ID)
		{
			// Check if the user already exists
			var existingUser = db.Users.SingleOrDefault(user => user.LiU_ID == LiU_ID);
			if (existingUser != null)
			{
				return BadRequest("User already exists.");
			}

			// Create a new user
			db.Add(new User { LiU_ID = LiU_ID });
			db.SaveChanges();

			return Ok();
		}
	}
}
