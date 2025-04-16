using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class UserController(TrsDbContext db) : ControllerBase
	{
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
				var userView = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId };
				userViews.Add(userView);
			});

			return Ok(userViews);
		}
	}
}
