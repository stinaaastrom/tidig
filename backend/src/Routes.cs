// File: RouteExtensions.cs
using Microsoft.AspNetCore.Builder;

namespace backend.src
{
	public static class Routes
	{
		public static void wfijiesjgies(this WebApplication app)
		{
			app.MapGet("/myroute1", () => "Route 1");
			app.MapGet("/myroute2", () => "Route 2");

			app.MapPost(
				"/log2",
				async (HttpContext context, LogsDbContext db) =>
				{
					var json = await context.Request.ReadFromJsonAsync<Log2>();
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
		}
	}
}
