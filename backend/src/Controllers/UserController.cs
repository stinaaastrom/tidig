using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using Microsoft.EntityFrameworkCore;
	using Models;
	using Services;

	[ApiController]
	public class UserController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpGet("users")]
		public async Task<ActionResult<List<UserView>>> GetUserList(
			[FromQuery] Guid? taskId = null,
			[FromQuery] int count = 10,
			[FromQuery] string search = ""
		)
		{
			if (session.Role != Role.Admin)
			{
				return Unauthorized();
			}

			search = $"%{search}%";

			var userQuery = db
				.User.Include(user => user.TaskMembers)
				.Where(user =>
					EF.Functions.Like(user.LiuId, search)
					|| EF.Functions.Like(user.Name, search)
					|| EF.Functions.Like(user.Email, search)
				);

			// Non-null taskId removes any users that are in that task from the result
			if (taskId != null)
			{
				userQuery = userQuery.Where(user =>
					!user.TaskMembers.Any(tm => tm.TaskId == taskId)
				);
			}

			var users = await userQuery.Take(count).ToListAsync();

			return Ok(users.Select(user => user.ToUserView()).ToList());
		}

		[HttpGet("user")]
		public async Task<ActionResult<UserView>> GetUser([FromQuery] Guid userId)
		{
			// Check if the recieved userId is empty or not a valid Guid. If so, use the session userId.
			if (userId == Guid.Empty || session.Role == Role.User)
			{
				userId = session.UserId;
			}

			var user = await db.User.Where(user => user.Id == userId).SingleOrDefaultAsync();

			if (user == null)
			{
				return BadRequest();
			}

			return Ok(user.ToUserView());
		}

		//curl -X PUT "http://localhost:5142/user" \  -H "Content-Type: application/json" \  -d '{"Id":"00000000-0000-0000-0000-000000000001","LiuId":"fakeuser2","EmploymentRate":"100","Name":"Fake Name"}'
		[HttpPut("user")]
		public async Task<ActionResult<UserView>> UpdateUser([FromBody] UserEdit userEdit)
		{
			// Non-admin can't edit other users
			if (session.Role != Role.Admin && userEdit.Id != session.UserId)
			{
				return Unauthorized();
			}
			// Check if the recieved userId is empty or not a valid Guid. If so, use the session userId.
			if (userEdit.Id == Guid.Empty)
			{
				return BadRequest();
			}

			var user = await db.User.Where(user => user.Id == userEdit.Id).SingleOrDefaultAsync();

			if (user == null)
			{
				return BadRequest();
			}

			//Update the user with the new values.
			if (userEdit.LiuId != null)
			{
				user.LiuId = userEdit.LiuId;
			}
			if (userEdit.EmploymentPercentage != null)
			{
				user.EmploymentPercentage = userEdit.EmploymentPercentage.Value;
			}
			if (userEdit.Email != null)
			{
				user.Email = userEdit.Email;
			}
			if (userEdit.Name != null)
			{
				user.Name = userEdit.Name;
			}

			await db.SaveChangesAsync();

			return Ok(user.ToUserView());
		}

		[HttpPost("favourite")]
		public async Task<ActionResult> AddFavourite(FavouriteCreation favourite)
		{
			if (favourite.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db
				.Task.Where(task => task.Id == favourite.TaskId)
				.SingleOrDefaultAsync();

			if (task == null)
			{
				return BadRequest();
			}

			var user = await db
				.User.Where(user => user.Id == session.UserId)
				.Select(user => user.Id)
				.SingleOrDefaultAsync();

			if (user == Guid.Empty)
			{
				Console.WriteLine("User not found.");
				return BadRequest();
			}

			// Check if the favorite already exists
			var existingFavorite = await db.Set<Favourite>().FindAsync(user, favourite.TaskId);

			if (existingFavorite != null)
			{
				// Favorite already exists, no need to add it again
				return Ok();
			}

			// Add the new favorite directly to the Favourites DbSet
			await db.Set<Favourite>().AddAsync(new Favourite { TaskId = task.Id, UserId = user });

			await db.SaveChangesAsync();

			return Ok();
		}

		[HttpDelete("favourite")]
		public async Task<ActionResult> RemoveFavourite(FavouriteCreation favourite)
		{
			if (favourite.TaskId == Guid.Empty)
			{
				return BadRequest();
			}

			var task = await db
				.Task.Include(task => task.Favourites)
				.Where(task => task.Id == favourite.TaskId)
				.SingleOrDefaultAsync();

			if (task == null)
			{
				return BadRequest();
			}

			var user = await db
				.User.Where(user => user.Id == session.UserId)
				.Select(user => user.Id)
				.SingleOrDefaultAsync();

			if (user == Guid.Empty)
			{
				return BadRequest();
			}

			foreach (Favourite fav in task.Favourites)
			{
				Console.WriteLine(fav.UserId);
			}

			var favouriteToRemove = task.Favourites.SingleOrDefault(fav => fav.UserId == user);

			if (favouriteToRemove != null)
			{
				task.Favourites.Remove(favouriteToRemove);
				await db.SaveChangesAsync();
			}
			else
			{
				Console.WriteLine("Favourite not found.");
				Console.WriteLine("UserId: " + user);
				Console.WriteLine("TaskId: " + task.Id);
				return BadRequest();
			}

			return Ok();
		}
	}
}
