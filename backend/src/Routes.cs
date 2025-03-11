using Microsoft.EntityFrameworkCore;

namespace backend.src
{
	using Models;

	public static class Routes
	{
		public static void SetupRoutes(this WebApplication app)
		{
			app.MapPost(
				"/log2",
				async (HttpContext context, TrsDbContext db) =>
				{
					var json = await context.Request.ReadFromJsonAsync<Log2>();
					Console.WriteLine(json.ToString());
					if (json != null)
					{
						var value = json.Value;
						db.Logs.Add(new Log { Value = value });
						db.SaveChanges();
						// print to stdout too
						Console.WriteLine($"Logged value: {value}");
						return Results.Ok();
					}
					else
					{
						return Results.BadRequest();
					}
				}
			);

			app.MapGet(
				"/all_logs",
				async (HttpContext context, TrsDbContext db) =>
				{
					return await db.Logs.ToListAsync();
				}
			);

			app.MapPost(
				"/assignment",
				async (HttpContext context, TrsDbContext db) =>
				{
					Assignment? assignmentJson;
					try
					{
						assignmentJson = await context.Request.ReadFromJsonAsync<Assignment>();
					}
					catch
					{
						return Results.BadRequest();
					}

					if (assignmentJson == null)
					{
						return Results.BadRequest();
					}

					db.Assignments.Add(assignmentJson);
					db.SaveChanges();
					// print to stdout too

					return Results.Ok();
				}
			);
		}
	}
}
