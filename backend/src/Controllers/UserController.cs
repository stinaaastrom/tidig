using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;
	using Namotion.Reflection;

	/*
	TODO: first time users log in we neeed to create them!
	*/
	[ApiController]
	public class UserController(TrsDbContext db) : ControllerBase
	{
		// [HttpPost("user")]
		// public ActionResult CreateUser(string LiU_ID)
		// {
		// 	// Check if the user already exists
		// 	var existingUser = db.User.SingleOrDefault(user => user.LiuId == LiU_ID);
		// 	if (existingUser != null)
		// 	{
		// 		return BadRequest("User already exists.");
		// 	}

		// 	// Create a new user
		// 	db.Add(new User { LiuId = LiU_ID });
		// 	db.SaveChanges();

		// 	return Ok();
		// }

		[HttpGet("users")]
		public ActionResult<List<UserView>> GetUserList(
			[FromQuery] int count = 10,
			[FromQuery] string search = ""
		)
		{
			List<UserView> userViews = [];

			search = $"%{search}%";

			var users = db
				.User.Include(user => user.Task)
				.Where(user => EF.Functions.Like(user.LiuId, search))
				.Take(count)
				.ToList();

			users.ForEach(user =>
			{
				var userView = new UserView { Id = user.Id, LiuId = user.LiuId };
				userViews.Add(userView);
			});

			return Ok(userViews);
		}
	}
}
