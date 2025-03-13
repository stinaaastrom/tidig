using Microsoft.EntityFrameworkCore;

namespace backend.src
{
	using Microsoft.AspNetCore.Mvc;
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
					AssignmentCreation? assignmentCreation;
					try
					{
						assignmentCreation =
							await context.Request.ReadFromJsonAsync<AssignmentCreation>();
					}
					catch
					{
						return Results.BadRequest();
					}

					if (assignmentCreation == null)
					{
						return Results.BadRequest();
					}

					db.Assignments.Add(
						new Assignment
						{
							Activity = assignmentCreation.Activity,
							Name = assignmentCreation.Name,
							StartDate = assignmentCreation.StartDate ?? DateTime.Today,
							GroupId = "debug-test-trs-group", // TODO: fix this, actualyll get from LiU API
						}
					);
					db.SaveChanges();
					// print to stdout too

					return Results.Ok();
				}
			);

			// app.MapPut()

			app.MapGet(
				"/assignments",
				(HttpContext context, TrsDbContext db) =>
				{
					var assignments = db.Assignments.ToList();
					return assignments.Select(assignment => new AssignmentView
					{
						GroupId = assignment.GroupId,
						Activity = assignment.Activity,
						Name = assignment.Name,
						Members = new string[] { "debug-test-trs-member" }, // TODO: fix this, actually get from LiU API
						StartDate = assignment.StartDate,
						EndDate = assignment.EndDate,
					});
				}
			);

			app.MapGet(
				"/assignment",
				async (HttpContext context, TrsDbContext db) =>
				{
					AssignmentFetch? assignmentFetch;
					try
					{
						assignmentFetch =
							await context.Request.ReadFromJsonAsync<AssignmentFetch>();
					}
					catch
					{
						return Results.BadRequest();
					}

					if (assignmentFetch == null)
					{
						return Results.BadRequest();
					}

					var assignments = await db
						.Assignments.Where(assignment =>
							assignment.GroupId == assignmentFetch.GroupId
						)
						.ToListAsync();

					return Results.Ok(
						assignments.Select(assignment => new AssignmentView
						{
							GroupId = assignment.GroupId,
							Activity = assignment.Activity,
							Name = assignment.Name,
							Members = new string[] { "debug-test-trs-member" }, // TODO: fix this, actually get from LiU API
							StartDate = assignment.StartDate,
							EndDate = assignment.EndDate,
						})
					);
				}
			);

			app.MapPut(
				"/assignment",
				([FromBody] AssignmentEdit assignmentEdit, TrsDbContext db) =>
				{
					var assignment = db
						.Assignments.Where(assignment =>
							assignment.GroupId == assignmentEdit.GroupId
						)
						.Single();
					// var assignment = db.Assignments.First(assignment =>
					// 	assignment.GroupId == assignmentEdit.GroupId
					// );

					assignment.Activity = assignmentEdit.Activity ?? assignment.Activity;
					assignment.Name = assignmentEdit.Name ?? assignment.Name;
					assignment.StartDate = assignmentEdit.StartDate ?? assignment.StartDate;
					assignment.EndDate = assignmentEdit.EndDate ?? assignment.EndDate;

					db.SaveChanges();

					return Results.Ok;

					// return Results.Ok(
					// 	assignments.Select(assignment => new AssignmentView
					// 	{
					// 		GroupId = assignment.GroupId,
					// 		Activity = assignment.Activity,
					// 		Name = assignment.Name,
					// 		Members = new string[] { "debug-test-trs-member" }, // TODO: fix this, actually get from LiU API
					// 		StartDate = assignment.StartDate,
					// 		EndDate = assignment.EndDate,
					// 	})
					// );
				}
			);
		}
	}
}
