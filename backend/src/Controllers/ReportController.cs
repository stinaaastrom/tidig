using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	public class ReportController(TrsDbContext db, SessionContext session) : ControllerBase
	{
		[HttpGet("report/user")]
		public async Task<ActionResult<List<ReportRow<UserView>>>> GetUserReport(
			[FromQuery] int year = -1
		)
		{
			// Default to the current year if year is -1
			year = year == -1 ? DateTime.Now.Year : year;

			// Get all users with their time entries for the specified year in a single query
			var users = await db
				.User // Note: changed 'User' to 'Users' assuming that's your DbSet name
				.Include(u => u.Times.Where(t => t.Date.Year == year))
				.ToListAsync();

			// Process the data in memory to create the report rows
			var reportRows = users
				.Select(user => new ReportRow<UserView>
				{
					Item = new UserView { Id = user.Id.ToString(), LiuId = user.LiuId },
					Name = user.LiuId, // Using LiuId as the display name
					Values = Enum.GetValues<Month>()
						.Select(month => new MonthValue
						{
							Month = month,
							Minutes = user
								.Times.Where(t =>
									t.Date.Month == (int)month + 1 && t.Date.Year == year
								)
								.Sum(t => t.Minutes),
						})
						.ToList(),
				})
				.ToList();

			return Ok(reportRows);
		}
	}
}
