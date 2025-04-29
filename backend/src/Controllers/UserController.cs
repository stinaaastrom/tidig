using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class UserController(TrsDbContext db, SessionContext session) : ControllerBase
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
				.User.Include(user => user.TaskMembers)
				.Where(user => EF.Functions.Like(user.LiuId, search))
				.Take(count)
				.ToList();

			users.ForEach(user =>
			{
				var userView = new UserView
				{
					Id = user.Id,
					LiuId = user.LiuId,
					Name = user.Name,
					EmploymentRate = user.EmploymentRate,
				};
				userViews.Add(userView);
			});

			return Ok(userViews);
		}

		[HttpGet("user")]
		public ActionResult<List<UserView>> GetUser([FromQuery] Guid userId)
		{
			// Check if the recieved userId is empty or not a valid Guid. If so, use the session userId.
			if (userId == Guid.Empty)
			{
				userId = session.UserId;
			}

			var user = db.User.Where(user => user.Id == userId).SingleOrDefault();

			if (user == null)
			{
				return BadRequest();
			}

			return Ok(user.ToUserView());
		}

		//curl -X PUT "http://localhost:5142/user" \  -H "Content-Type: application/json" \  -d '{"Id":"00000000-0000-0000-0000-000000000001","LiuId":"fakeuser2","EmploymentRate":"100","Name":"Fake Name"}'
		[HttpPut("user")]
		public ActionResult<List<UserView>> UpdateUser([FromBody] UserEdit userEdit)
		{
			// Check if the recieved userId is empty or not a valid Guid. If so, use the session userId.
			if (userEdit == null || userEdit.Id == Guid.Empty)
			{
				return BadRequest();
			}

			var user = db.User.Where(user => user.Id == userEdit.Id).SingleOrDefault();

			if (user == null)
			{
				return BadRequest();
			}

			//Update the user with the new values.
			if (userEdit.LiuId != null)
			{
				user.LiuId = userEdit.LiuId;
			}
			if (userEdit.EmploymentRate != null)
			{
				user.EmploymentRate = userEdit.EmploymentRate;
			}
			if (userEdit.Name != null)
			{
				user.Name = userEdit.Name;
			}

			db.SaveChanges();

			return Ok(user.ToUserView());
		}

		[HttpPost("user")]
		public ActionResult<List<UserView>> CreateUser([FromBody] UserCreation userCreation)
		{
			// Check if the recieved userId is empty or not a valid Guid. If so, use the session userId.
			if (userCreation == null || userCreation.LiuId == null)
			{
				return BadRequest();
			}

			//Check if the user already exists.
			var existingUser = db
				.User.Where(user => user.LiuId == userCreation.LiuId)
				.SingleOrDefault();

			if (existingUser != null)
			{
				return BadRequest();
			}

			User user = new User
			{
				Id = Guid.NewGuid(),
				LiuId = userCreation.LiuId,
				Name = userCreation.Name ?? "no name given",
				EmploymentRate = userCreation.EmploymentRate ?? "unknown",
			};

			db.User.Add(user);

			db.SaveChanges();

			return Ok(user.ToUserView());
		}

		[HttpPost("favourite")] // TODO: Make sure user is a member of the task before adding a favourite.
		public ActionResult AddFavourite(FavouriteCreation favourite)
		{
			if (favourite.TaskId == Guid.Empty)
			{
				Console.WriteLine("Invalid favourite data.");
				return BadRequest();
			}

			var task = db
				.Task.Include(task => task.Favourites)
				.Where(task => task.Id == favourite.TaskId)
				.SingleOrDefault();

			if (task == null)
			{
				return BadRequest();
			}

			var user = db
				.User.Where(user => user.Id == session.UserId)
				.Select(user => user.Id)
				.SingleOrDefault();

			if (user == Guid.Empty)
			{
				Console.WriteLine("User not found.");
				return BadRequest();
			}

			foreach (Favourite fav in task.Favourites)
			{
				Console.WriteLine(fav.UserId);
			}

			// Make sure we dont add double.
			if (task.Favourites.Any(fav => fav.UserId == user))
			{
				return BadRequest();
			}
			Console.WriteLine("Adding favourite");

			task.Favourites.Add(
				new Favourite
				{
					TaskId = task.Id,
					UserId = user,
					User = db.User.Where(u => u.Id == user).SingleOrDefault(),
					Task = db.Task.Where(t => t.Id == task.Id).SingleOrDefault(),
				}
			);

			db.SaveChanges();

			return Ok();
		}

		[HttpDelete("favourite")]
		public ActionResult RemoveFavourite(FavouriteCreation favourite)
		{
			if (favourite.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = db
				.Task.Include(task => task.Favourites)
				.Where(task => task.Id == favourite.TaskId)
				.SingleOrDefault();

			if (task == null)
			{
				return BadRequest();
			}

			var user = db
				.User.Where(user => user.Id == session.UserId)
				.Select(user => user.Id)
				.SingleOrDefault();

			if (user == Guid.Empty)
			{
				return BadRequest();
			}

			foreach (Favourite fav in task.Favourites)
			{
				Console.WriteLine(fav.UserId);
			}

			// Make sure the favourization exists.
			if (!task.Favourites.Any(fav => fav.UserId == user))
			{
				Console.WriteLine("Favourite not found.");
				Console.WriteLine("UserId: " + user);
				Console.WriteLine("TaskId: " + task.Id);
				return BadRequest();
			}

			var favouriteToRemove = task.Favourites.SingleOrDefault(fav => fav.UserId == user);

			if (favouriteToRemove != null)
			{
				task.Favourites.Remove(favouriteToRemove);
				db.SaveChanges();
			}
			else
			{
				return BadRequest();
			}

			return Ok();
		}
	}
}
